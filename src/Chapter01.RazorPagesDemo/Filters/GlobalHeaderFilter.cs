using Microsoft.AspNetCore.Mvc.Filters;

namespace RazorPagesDemo.Filters;

// ============================================================================
// جلسات ۲۷ تا ۲۹: یک Page Filter سراسری (Global) از نوع Async
// این فیلتر در Program.cs با AddMvcOptions برای «همه صفحات» ثبت شده است.
// کار آن اضافه کردن یک هدر به پاسخ است تا در ابزار Developer Tools دیده شود.
// ============================================================================
public class GlobalHeaderFilter : IAsyncPageFilter
{
    // این متد بعد از انتخاب Handler و قبل از Model Binding اجرا می‌شود.
    public Task OnPageHandlerSelectionAsync(PageHandlerSelectedContext context)
    {
        return Task.CompletedTask;
    }

    // این متد دور اجرای Handler را احاطه می‌کند:
    // کد قبل از next() قبل از Handler و کد بعد از next() بعد از Handler اجرا می‌شود.
    public async Task OnPageHandlerExecutionAsync(PageHandlerExecutingContext context, PageHandlerExecutionDelegate next)
    {
        context.HttpContext.Response.Headers["X-Course-Filter"] = "GlobalHeaderFilter";

        // فراخوانی ادامه خط لوله (در نهایت خود Handler صفحه اجرا می‌شود)
        await next();
    }
}
