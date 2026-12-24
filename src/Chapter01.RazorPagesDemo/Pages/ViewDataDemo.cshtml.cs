using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RazorPagesDemo.Pages;

// ============================================================================
// جلسه ۱۲: انتقال داده با ViewData و TempData
//   - ViewData: فقط در همان درخواست معتبر است (مثل ViewData["Title"]).
//   - TempData: در درخواست بعدی (بعد از Redirect) هم در دسترس است و بعد پاک می‌شود.
// ============================================================================
public class ViewDataDemoModel : PageModel
{
    // TempData می‌تواند به‌صورت یک Property با Attribute [TempData] تعریف شود.
    [TempData]
    public string? FlashMessage { get; set; }

    public void OnGet()
    {
        // مقادیر ViewData فقط برای همین درخواست هستند و در Layout هم قابل استفاده‌اند.
        ViewData["Message"] = "این مقدار با ViewData در همین درخواست ارسال شده و در رندر شدن صفحه دیده می‌شود.";
    }

    public IActionResult OnPost()
    {
        // مقدار TempData ذخیره می‌شود و بعد از Redirect در درخواست بعدی خوانده می‌شود.
        FlashMessage = $"این پیام با TempData ارسال شد و بعد از Redirect نمایش داده می‌شود. زمان: {DateTime.Now:HH:mm:ss}";
        return RedirectToPage();
    }
}
