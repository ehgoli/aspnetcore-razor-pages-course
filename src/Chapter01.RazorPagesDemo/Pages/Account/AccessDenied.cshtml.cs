using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RazorPagesDemo.Pages.Account;

// ============================================================================
// جلسه ۳۱ و ۳۲: صفحه «دسترسی غیرمجاز»
// این صفحه در تنظیمات کوکی به‌عنوان AccessDeniedPath معرفی شده است.
// کد وضعیت پاسخ را صریحاً ۴۰۳ قرار می‌دهیم تا صفحه واقعاً 403 برگرداند.
// ============================================================================
public class AccessDeniedModel : PageModel
{
    public void OnGet()
    {
        Response.StatusCode = StatusCodes.Status403Forbidden;
    }
}
