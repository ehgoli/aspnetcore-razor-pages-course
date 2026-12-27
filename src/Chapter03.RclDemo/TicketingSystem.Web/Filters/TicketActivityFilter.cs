using System.Diagnostics;
using Microsoft.AspNetCore.Mvc.Filters;

namespace TicketingSystem.Filters;

// ============================================================================
// Session 12: custom filter for logging user activity on /Tickets pages
// This filter is applied to all pages in the Tickets folder via a convention in Program.cs.
// ============================================================================
public class TicketActivityFilter : IAsyncPageFilter, IOrderedFilter
{
    private readonly ILogger<TicketActivityFilter> _logger;

    public TicketActivityFilter(ILogger<TicketActivityFilter> logger)
    {
        _logger = logger;
    }

    // Lower number = runs earlier among filters
    public int Order => 50;

    public Task OnPageHandlerSelectionAsync(PageHandlerSelectedContext context)
    {
        return Task.CompletedTask;
    }

    public async Task OnPageHandlerExecutionAsync(PageHandlerExecutingContext context, PageHandlerExecutionDelegate next)
    {
        var stopwatch = Stopwatch.StartNew();
        var page = context.ActionDescriptor.ViewEnginePath;
        var handler = context.HandlerMethod?.Name ?? "None";
        var user = context.HttpContext.User.Identity?.Name ?? "مهمان";

        // HTTP header values must be ASCII; therefore we only put the page name and Handler in the header.
        context.HttpContext.Response.Headers["X-Ticket-Audit"] = $"{page}:{handler}";

        _logger.LogInformation(
            "[TicketAudit] کاربر {User} صفحه {Page} با Handler {Handler} را اجرا کرد.",
            user, page, handler);

        await next();

        stopwatch.Stop();
        _logger.LogInformation(
            "[TicketAudit] پایان اجرای {Page} ({Handler}) - مدت: {Elapsed} میلی‌ثانیه",
            page, handler, stopwatch.ElapsedMilliseconds);
    }
}
