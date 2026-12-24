using Microsoft.AspNetCore.Mvc.Filters;

namespace RazorPagesDemo.Filters;

// ============================================================================
// جلسه ۲۷: نمایش چرخه حیات یک Page Filter به‌صورت همزمان (Sync)
// این فیلتر به‌صورت Attribute روی صفحه FiltersDemo اعمال شده است.
// ترتیب اجرای متدها:
//   ۱) OnPageHandlerSelected   → بعد از انتخاب Handler، قبل از Model Binding
//   ۲) OnPageHandlerExecuting  → بعد از Model Binding، قبل از اجرای Handler
//   ۳) OnPageHandlerExecuted   → بعد از اجرای Handler، قبل از اجرای Result
// ============================================================================
public class PageLifecycleFilter : Attribute, IPageFilter
{
    public void OnPageHandlerSelected(PageHandlerSelectedContext context)
    {
        context.HttpContext.Response.Headers["X-Filter-Lifecycle"] = "Selected";
    }

    public void OnPageHandlerExecuting(PageHandlerExecutingContext context)
    {
        // اگر بخواهیم اجرای Handler را متوقف کنیم (Short-circuit)، می‌توانیم
        // در اینجا context.Result را مقداردهی کنیم.
        context.HttpContext.Response.Headers["X-Filter-Lifecycle"] =
            $"{context.HttpContext.Response.Headers["X-Filter-Lifecycle"]},Executing";
    }

    public void OnPageHandlerExecuted(PageHandlerExecutedContext context)
    {
        context.HttpContext.Response.Headers["X-Filter-Lifecycle"] =
            $"{context.HttpContext.Response.Headers["X-Filter-Lifecycle"]},Executed";
    }
}
