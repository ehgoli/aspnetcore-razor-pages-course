using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RazorPagesDemo.Pages;

// ============================================================================
// جلسه ۹: آشنایی با Page Handlerها
// در Razor Pages به‌جای نام‌گذاری Handler بر اساس HTTP Method (مثل MVC)،
// می‌توانیم چند Handler با نام‌های مختلف داشته باشیم: OnPostApprove، OnPostReject و ...
// در HTML با asp-page-handler="Approve" مشخص می‌کنیم کدام Handler اجرا شود.
// ============================================================================
public class HandlersDemoModel : PageModel
{
    // جلسه ۱۲: TempData برای نگه‌داری پیام پس از Redirect (الگوی PRG)
    [TempData]
    public string? Message { get; set; }

    // برای نمایش اینکه در درخواست جاری کدام Handler اجرا شده است
    public string CurrentHandler { get; private set; } = "OnGet";

    public void OnGet()
    {
    }

    // نام Handler در URL به صورت ?handler=Approve تولید می‌شود.
    // این Handler به‌جای Redirect، مستقیم صفحه را برمی‌گرداند (PageResult).
    public IActionResult OnPostApprove()
    {
        CurrentHandler = nameof(OnPostApprove);
        return Page();
    }

    // این Handler از الگوی Post/Redirect/Get استفاده می‌کند.
    public IActionResult OnPostReject()
    {
        Message = "Handler «رد» (OnPostReject) اجرا شد و با الگوی PRG به همین صفحه برگشتیم.";
        return RedirectToPage();
    }

    // نام Handler می‌تواند بخشی از آدرس صفحه مقصد هم باشد.
    public IActionResult OnPostDelete()
    {
        Message = "Handler «حذف» (OnPostDelete) اجرا شد. در پروژه واقعی اینجا رکورد حذف می‌شود.";
        return RedirectToPage("/HandlersDemo");
    }
}
