// ============================================================================
//  Chapter 1 demo project for the "Razor Pages in ASP.NET Core" course
//  ---------------------------------------------------------------------------
//  This file is the application's entry point and demonstrates almost all services and middleware
//  used across the 32 sessions of Chapter 1 with explanatory comments.
//  Each section mentions the relevant session number to make the code easier to find.
// ============================================================================

using System.Text.Encodings.Web;
using System.Text.Unicode;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.WebEncoders;
using RazorPagesDemo.Data;
using RazorPagesDemo.Filters;
using RazorPagesDemo.Services;

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------------------------
// 0) Display Persian characters directly in the HTML output
// ---------------------------------------------------------------------------
// By default, Razor encodes non-English characters (such as Persian) as
// HTML entities like &#x633;. With the setting below, Persian text stays readable in HTML.
builder.Services.Configure<WebEncoderOptions>(options =>
{
    options.TextEncoderSettings = new TextEncoderSettings(UnicodeRanges.All);
});

// ---------------------------------------------------------------------------
// 1) Register Razor Pages services (Sessions 3 and 4)
// ---------------------------------------------------------------------------
// AddRazorPages registers the services required for Pages and PageModel.
// The options argument is used to define conventions (Session 30).
builder.Services
    .AddRazorPages(options =>
    {
        // Session 30: Add a custom route for the About page
        // Besides /About, the Pages/About.cshtml page is also available at /about-us.
        options.Conventions.AddPageRoute("/About", "about-us");

        // Sessions 29 and 30: Apply settings to all pages in a folder without adding an attribute
        // to every individual page. Here we configure the Pages/Requests folder.
        options.Conventions.AddFolderApplicationModelConvention("/Requests", model =>
        {
            // The PageAuditFilter runs on all pages in this folder (Sessions 28 and 29).
            model.Filters.Add(new ServiceFilterAttribute(typeof(PageAuditFilter)));
            // All pages in this folder require the user to be signed in (Session 31).
            model.Filters.Add(new AuthorizeFilter());
        });

        // Session 31: Restrict the entire /Account folder to signed-in users
        options.Conventions.AuthorizeFolder("/Account");

        // However, the Login, Register, and AccessDenied pages must be open to everyone.
        options.Conventions.AllowAnonymousToPage("/Account/Login");
        options.Conventions.AllowAnonymousToPage("/Account/Register");
        options.Conventions.AllowAnonymousToPage("/Account/AccessDenied");
    })
    // Sessions 27 to 29: Register a global Page Filter (Global Filter)
    // This filter runs on all pages of the site and adds a header to the response.
    .AddMvcOptions(options =>
    {
        options.Filters.Add<GlobalHeaderFilter>();
    });

// ---------------------------------------------------------------------------
// 2) MVC alongside Razor Pages (Session 7)
// ---------------------------------------------------------------------------
// So that we also have a sample controller (StatusController) alongside the pages.
builder.Services.AddControllersWithViews();

// ---------------------------------------------------------------------------
// 3) EF Core + SQLite (Session 20)
// ---------------------------------------------------------------------------
// The ConnectionString is defined in the appsettings.json file.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// ---------------------------------------------------------------------------
// 4) Custom services for this demo project
// ---------------------------------------------------------------------------
// DemoUserStore: sample users for authentication (Session 31) and PageRemote (Session 18)
builder.Services.AddSingleton<DemoUserStore>();

// PageAuditFilter is created via DI so that ILogger can be injected into it (Session 28).
builder.Services.AddScoped<PageAuditFilter>();

// ---------------------------------------------------------------------------
// 5) Cookie-based authentication and authorization (Session 31)
// ---------------------------------------------------------------------------
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        // If the user is not signed in, they are redirected to this path.
        options.LoginPath = "/Account/Login";
        // If the user is signed in but not authorized (403), they are redirected to this path.
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.Cookie.Name = "RazorPagesDemo.Auth";
        options.ExpireTimeSpan = TimeSpan.FromHours(2);
        options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization();

var app = builder.Build();

// ---------------------------------------------------------------------------
// Create the SQLite database and seed initial data on first run (Session 20)
// ---------------------------------------------------------------------------
// In real projects, it is better to use Migrations; for simplicity in this demo
// we have used EnsureCreated.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
    DbInitializer.Seed(db);
}

// ---------------------------------------------------------------------------
// Request processing pipeline (Middleware Pipeline)
// ---------------------------------------------------------------------------
if (!app.Environment.IsDevelopment())
{
    // Session 22: In the Production environment, unhandled errors are redirected to the /Error page.
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

// Sessions 22 and 32: For status codes (404, 403, 400, etc.), an appropriate page is displayed.
// The status code middleware preserves the original status code and re-executes the /Errors/StatusCode page.
app.UseStatusCodePagesWithReExecute("/Errors/StatusCode", "?code={0}");

app.UseHttpsRedirection();

// Serving static files from the wwwroot folder (Session 3)
app.UseStaticFiles();

app.UseRouting();

// The order of these two middlewares matters: Authentication first, then Authorization (Session 31)
app.UseAuthentication();
app.UseAuthorization();

// Session 7: MVC routes alongside Razor Pages
// Example: /mvc/status  →  StatusController.Index
// Example: /mvc/status/details/5  →  StatusController.Details(id = 5)
app.MapControllerRoute(
    name: "mvc",
    pattern: "mvc/{controller=Status}/{action=Index}/{id?}");

// Sessions 3 and 4: Enable Razor Pages routes
app.MapRazorPages();

app.Run();
