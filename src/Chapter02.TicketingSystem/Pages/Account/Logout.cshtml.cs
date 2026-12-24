using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace TicketingSystem.Pages.Account;

// ============================================================================
// جلسه ۴: خروج از حساب کاربری
// خروج فقط با درخواست POST انجام می‌شود تا با یک لینک یا تصویر خارجی
// (CSRF) کاربر به‌صورت ناخواسته خارج نشود؛ Razor Pages به‌طور خودکار
// توکن Anti-forgery فرم را بررسی می‌کند.
// ============================================================================
public class LogoutModel : PageModel
{
    public IActionResult OnGet()
    {
        // ورود مستقیم با GET به این صفحه معنا ندارد؛ به داشبورد برمی‌گردیم.
        return RedirectToPage("/Index");
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        TempData["Toast"] = "با موفقیت از سامانه خارج شدید.";
        return RedirectToPage("/Index");
    }
}
