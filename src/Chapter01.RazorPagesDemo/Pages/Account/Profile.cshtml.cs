using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RazorPagesDemo.Pages.Account;

// ============================================================================
// جلسه ۳۱: این صفحه به‌خاطر Convention «AuthorizeFolder("/Account")» فقط
// برای کاربران واردشده قابل دسترسی است.
// ============================================================================
public class ProfileModel : PageModel
{
    public void OnGet()
    {
    }
}
