using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TicketingSystem.InputModels;
using TicketingSystem.Services;

namespace TicketingSystem.Pages.Account;

// ============================================================================
// جلسه ۴: ورود کاربر با Cookie Authentication
//   - کاربران نمونه از DemoUserStore خوانده می‌شوند (admin / agent / user / reza)
//   - پس از ورود موفق، Claimهای Name، NameIdentifier و Role ساخته می‌شوند.
//   - در Program.cs صفحه Login از طریق Convention برای مهمان‌ها باز است.
// ============================================================================
public class LoginModel : PageModel
{
    private readonly DemoUserStore _users;

    public LoginModel(DemoUserStore users)
    {
        _users = users;
    }

    [BindProperty]
    public LoginInputModel Input { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string? ReturnUrl { get; set; }

    public IActionResult OnGet()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToPage("/Index");
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var user = _users.Validate(Input.UserName, Input.Password);
        if (user is null)
        {
            // خطای عمومی: مشخص نمی‌کنیم نام کاربری اشتباه است یا رمز عبور (نکته امنیتی)
            ModelState.AddModelError(string.Empty, "نام کاربری یا رمز عبور اشتباه است.");
            return Page();
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.UserName),
            new(ClaimTypes.Name, user.DisplayName),
            new(ClaimTypes.Role, user.Role)
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties { IsPersistent = Input.RememberMe });

        TempData["Toast"] = $"خوش آمدید، {user.DisplayName}!";

        // جلوگیری از Open Redirect: فقط آدرس‌های محلی همین سایت مجاز هستند.
        if (!string.IsNullOrEmpty(ReturnUrl) && Url.IsLocalUrl(ReturnUrl))
        {
            return LocalRedirect(ReturnUrl);
        }

        return RedirectToPage("/Index");
    }
}
