// ============================================================================
//  Chapter 3 host project: TicketingSystem.Web
//  ---------------------------------------------------------------------------
//  This is the same ticketing project from Chapter 2, which now receives the
//  shared UI pieces (Layout, Partials, help pages, and Static files) from the
//  TicketingSystem.Rcl library. The only work needed to enable the library:
//      builder.Services.AddTicketingSharedUi();
//  and a project reference (ProjectReference) to TicketingSystem.Rcl.csproj
// ============================================================================

using System.Text.Encodings.Web;
using System.Text.Unicode;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.WebEncoders;
using TicketingSystem.Data;
using TicketingSystem.Filters;
using TicketingSystem.Rcl;
using TicketingSystem.Services;

var builder = WebApplication.CreateBuilder(args);

// Render Persian letters directly in HTML output (instead of &#x...; codes)
builder.Services.Configure<WebEncoderOptions>(options =>
{
    options.TextEncoderSettings = new TextEncoderSettings(UnicodeRanges.All);
});

// ---------------------------------------------------------------------------
// Sessions 1 and 12 of Chapter 2: register Razor Pages with global conventions
// Session 2 of Chapter 3: register RCL library services and conventions
// ---------------------------------------------------------------------------
builder.Services
    .AddRazorPages(options =>
    {
        // All pages under the /Tickets folder require the user to be signed in.
        options.Conventions.AuthorizeFolder("/Tickets");

        // All /Account pages require sign-in, except Login and AccessDenied.
        options.Conventions.AuthorizeFolder("/Account");
        options.Conventions.AllowAnonymousToPage("/Account/Login");
        options.Conventions.AllowAnonymousToPage("/Account/AccessDenied");

        // Add the activity logging filter to all /Tickets pages via a convention
        options.Conventions.AddFolderApplicationModelConvention("/Tickets", model =>
        {
            model.Filters.Add(new ServiceFilterAttribute(typeof(TicketActivityFilter)));
        });
    });

// Call the RCL library extension method:
//   - registers the LibraryInfo service
//   - adds the custom /faq route for the library's /Help/Faq page
builder.Services.AddTicketingSharedUi();

// ---------------------------------------------------------------------------
// EF Core + SQLite
// ---------------------------------------------------------------------------
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Demo user store and activity filter
builder.Services.AddSingleton<DemoUserStore>();
builder.Services.AddScoped<TicketActivityFilter>();

// ---------------------------------------------------------------------------
// Cookie authentication and role management
// ---------------------------------------------------------------------------
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.Cookie.Name = "TicketingSystem.Auth";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization();

var app = builder.Build();

// Create the database and seed sample data on first run
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
    DbInitializer.Seed(db);
}

if (!app.Environment.IsDevelopment())
{
    // In Production, unhandled exceptions are displayed using the same unified error page.
    app.UseExceptionHandler("/Errors/StatusCode?code=500");
    app.UseHsts();
}

// Custom page for status codes (404, 403, 400, etc.)
app.UseStatusCodePagesWithReExecute("/Errors/StatusCode", "?code={0}");

app.UseHttpsRedirection();

// Session 5 of Chapter 3: UseStaticFiles serves both the host project's wwwroot files and the
// RCL library's Static files from the /_content/{AssemblyName}/... path.
app.UseStaticFiles();

app.UseRouting();

// The order of Authentication and Authorization is important
app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();

app.Run();
