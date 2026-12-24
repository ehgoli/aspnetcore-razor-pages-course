using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RazorPagesDemo.Pages.Account;

// ============================================================================
// جلسه ۳۱: خروج از حساب کاربری (فقط با درخواست POST برای جلوگیری از حمله CSRF)
// ============================================================================
public class LogoutModel : PageModel
{
    // اگر کسی این آدرس را با GET باز کند، به صفحه اصلی هدایت می‌شود.
    public IActionResult OnGet() => RedirectToPage("/Index");

    public async Task<IActionResult> OnPostAsync()
    {
        // پاک کردن کوکی احراز هویت
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToPage("/Index");
    }
}
