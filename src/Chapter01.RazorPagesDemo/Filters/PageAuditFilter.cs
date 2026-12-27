using System.Diagnostics;
using Microsoft.AspNetCore.Mvc.Filters;

namespace RazorPagesDemo.Filters;

// ============================================================================
// Session 28: Custom Razor Pages filter for logging page and handler execution
// This filter is applied both as an attribute on the FiltersDemo page and via
// a convention on all pages in the /Requests folder (Session 29).
// ============================================================================
public class PageAuditFilter : IAsyncPageFilter, IOrderedFilter
{
    private readonly ILogger<PageAuditFilter> _logger;

    // Because this filter is registered in DI, we can inject ILogger.
    public PageAuditFilter(ILogger<PageAuditFilter> logger)
    {
        _logger = logger;
    }

    // Filter execution order; a lower number means earlier execution.
    public int Order => 100;

    public Task OnPageHandlerSelectionAsync(PageHandlerSelectedContext context)
    {
        _logger.LogInformation(
            "[PageAudit] Handler انتخاب شد: صفحه {Page} - Handler {Handler}",
            context.ActionDescriptor.ViewEnginePath,
            context.HandlerMethod?.Name ?? "(بدون Handler)");

        return Task.CompletedTask;
    }

    public async Task OnPageHandlerExecutionAsync(PageHandlerExecutingContext context, PageHandlerExecutionDelegate next)
    {
        var stopwatch = Stopwatch.StartNew();
        var page = context.ActionDescriptor.ViewEnginePath;
        var handler = context.HandlerMethod?.Name ?? "None";

        // Before handler execution: set header and log the start
        // Note: HTTP header values must contain only ASCII characters; that is why we use "None".
        context.HttpContext.Response.Headers["X-Page-Audit"] = $"{page}:{handler}";
        _logger.LogInformation("[PageAudit] شروع اجرای {Page} ({Handler})", page, handler);

        // Execute the page handler
        await next();

        // After handler execution
        stopwatch.Stop();
        _logger.LogInformation(
            "[PageAudit] پایان اجرای {Page} ({Handler}) - مدت: {Elapsed} میلی‌ثانیه",
            page, handler, stopwatch.ElapsedMilliseconds);
    }
}
