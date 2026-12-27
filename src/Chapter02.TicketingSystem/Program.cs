// ============================================================================
//  Chapter 2 Practical Project: Ticketing System
//  ---------------------------------------------------------------------------
//  This project brings together what you learned in Chapter 1 in a realistic scenario:
//  creating tickets, replying, changing status, searching, pagination, access control,
//  Page Filters, and custom error pages.
// ============================================================================

using System.Text.Encodings.Web;
using System.Text.Unicode;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.WebEncoders;
using TicketingSystem.Data;
using TicketingSystem.Filters;
using TicketingSystem.Services;

var builder = WebApplication.CreateBuilder(args);

// Display Persian characters directly in HTML output (instead of &#x...; codes)
builder.Services.Configure<WebEncoderOptions>(options =>
{
    options.TextEncoderSettings = new TextEncoderSettings(UnicodeRanges.All);
});

// ---------------------------------------------------------------------------
// Sessions 1 and 12: Register Razor Pages with global conventions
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

        // Session 12: Add the activity-logging filter to all /Tickets pages via a convention
        // (without writing an attribute on each individual page)
        options.Conventions.AddFolderApplicationModelConvention("/Tickets", model =>
        {
            model.Filters.Add(new ServiceFilterAttribute(typeof(TicketActivityFilter)));
        });
    });

// ---------------------------------------------------------------------------
// Session 2: EF Core + SQLite
// ---------------------------------------------------------------------------
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Demo user service (Session 4) and activity filter (Session 12)
builder.Services.AddSingleton<DemoUserStore>();
builder.Services.AddScoped<TicketActivityFilter>();

// ---------------------------------------------------------------------------
// Session 4: Cookie authentication and role management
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

// ---------------------------------------------------------------------------
// Session 2: Create the database and seed sample data on first run
// ---------------------------------------------------------------------------
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
    DbInitializer.Seed(db);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

// Session 12: Custom page for status codes (404, 403, 400, ...)
app.UseStatusCodePagesWithReExecute("/Errors/StatusCode", "?code={0}");

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

// The order of Authentication and Authorization matters (Session 4)
app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();

app.Run();
