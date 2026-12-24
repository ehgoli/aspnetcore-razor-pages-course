using Microsoft.AspNetCore.Mvc.RazorPages;

namespace TicketingSystem.Pages.Account;

// ============================================================================
// جلسه ۱۱: صفحه دسترسی غیرمجاز (۴۰۳)
// وقتی کاربری وارد شده اما نقش لازم (مثلاً Admin) را ندارد،
// Cookie Authentication او را به این صفحه هدایت می‌کند (AccessDeniedPath).
// ============================================================================
public class AccessDeniedModel : PageModel
{
    public void OnGet()
    {
        // کد وضعیت واقعی ۴۰۳ را حفظ می‌کنیم تا مرورگر و ابزارها خطای دسترسی را ببینند.
        Response.StatusCode = StatusCodes.Status403Forbidden;
    }
}
