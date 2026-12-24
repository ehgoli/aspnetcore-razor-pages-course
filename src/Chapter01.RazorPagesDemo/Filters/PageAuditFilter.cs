using System.Diagnostics;
using Microsoft.AspNetCore.Mvc.Filters;

namespace RazorPagesDemo.Filters;

// ============================================================================
// جلسه ۲۸: فیلتر اختصاصی Razor Pages برای ثبت لاگ اجرای صفحه و Handler
// این فیلتر هم به‌صورت Attribute روی صفحه FiltersDemo اعمال شده و هم از طریق
// Convention روی همه صفحات پوشه /Requests (جلسه ۲۹).
// ============================================================================
public class PageAuditFilter : IAsyncPageFilter, IOrderedFilter
{
    private readonly ILogger<PageAuditFilter> _logger;

    // چون این فیلتر در DI ثبت شده، می‌توانیم ILogger را تزریق کنیم.
    public PageAuditFilter(ILogger<PageAuditFilter> logger)
    {
        _logger = logger;
    }

    // ترتیب اجرای فیلترها؛ عدد کمتر یعنی اجرای زودتر.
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

        // قبل از اجرای Handler: هدر و لاگ شروع
        // نکته: مقدار هدر HTTP باید فقط کاراکترهای ASCII داشته باشد؛ برای همین از "None" استفاده می‌کنیم.
        context.HttpContext.Response.Headers["X-Page-Audit"] = $"{page}:{handler}";
        _logger.LogInformation("[PageAudit] شروع اجرای {Page} ({Handler})", page, handler);

        // اجرای Handler صفحه
        await next();

        // بعد از اجرای Handler
        stopwatch.Stop();
        _logger.LogInformation(
            "[PageAudit] پایان اجرای {Page} ({Handler}) - مدت: {Elapsed} میلی‌ثانیه",
            page, handler, stopwatch.ElapsedMilliseconds);
    }
}
