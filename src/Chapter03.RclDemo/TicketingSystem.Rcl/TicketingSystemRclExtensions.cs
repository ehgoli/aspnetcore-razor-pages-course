using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.DependencyInjection;

namespace TicketingSystem.Rcl;

// ============================================================================
// Session 2 and 7, Chapter 3: Entry point of the class library (RCL) into the host application
// The host application only needs to call this extension method:
//     builder.Services.AddTicketingSharedUi();
// After that, the library's pages, layout, partials, and static files are available.
// ============================================================================
public static class TicketingSystemRclExtensions
{
    // Base URL of the library's static files (in the browser)
    public const string StaticFilesBasePath = "/_content/TicketingSystem.Rcl";

    public static IServiceCollection AddTicketingSharedUi(this IServiceCollection services)
    {
        // A sample service that provides library information to the RCL pages.
        services.AddSingleton(new LibraryInfo(
            Name: "TicketingSystem.Rcl",
            Version: "1.0.0",
            Description: "کتابخانه رابط کاربری مشترک دوره Razor Pages (Layout، Partialها، صفحات راهنما و فایل‌های Static)"));

        // Session 4: Adding a custom route for the library's FAQ page
        // This page is accessible both via the default route /Help/Faq and the short route /faq.
        // Note: Routes are case-insensitive, so the route "help/faq" should not be
        // registered because it is identical to the default route /Help/Faq and causes an AmbiguousMatch error.
        services.Configure<RazorPagesOptions>(options =>
        {
            options.Conventions.AddPageRoute("/Help/Faq", "faq");
        });

        return services;
    }
}

// Library information used in RCL pages through dependency injection (DI).
public record LibraryInfo(string Name, string Version, string Description);
