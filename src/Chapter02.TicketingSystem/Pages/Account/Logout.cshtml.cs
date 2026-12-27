using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace TicketingSystem.Pages.Account;

// ============================================================================
// Session 4: Sign out of the user account
// Sign-out is only performed via a POST request so that an external link or image
// (CSRF) cannot sign the user out unintentionally; Razor Pages automatically
// validates the form's anti-forgery token.
// ============================================================================
public class LogoutModel : PageModel
{
    public IActionResult OnGet()
    {
        // Navigating directly to this page with GET makes no sense; redirect back to the dashboard.
        return RedirectToPage("/Index");
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        TempData["Toast"] = "با موفقیت از سامانه خارج شدید.";
        return RedirectToPage("/Index");
    }
}
