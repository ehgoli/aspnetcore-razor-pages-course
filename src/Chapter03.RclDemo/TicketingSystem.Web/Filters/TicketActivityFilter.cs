using System.Diagnostics;
using Microsoft.AspNetCore.Mvc.Filters;

namespace TicketingSystem.Filters;

// ============================================================================
// جلسه ۱۲: فیلتر اختصاصی برای ثبت فعالیت کاربران روی صفحات /Tickets
// این فیلتر از طریق Convention در Program.cs روی همه صفحات پوشه Tickets اعمال شده است.
// ============================================================================
public class TicketActivityFilter : IAsyncPageFilter, IOrderedFilter
{
    private readonly ILogger<TicketActivityFilter> _logger;

    public TicketActivityFilter(ILogger<TicketActivityFilter> logger)
    {
        _logger = logger;
    }

    // عدد کمتر = اجرای زودتر بین فیلترها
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

        // مقدار هدر HTTP باید ASCII باشد؛ بنابراین فقط نام صفحه و Handler را در هدر می‌گذاریم.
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
