using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorPagesDemo.Services;

namespace RazorPagesDemo.Pages.Account;

// ============================================================================
// جلسه ۳۱: صفحه ورود و ایجاد کوکی احراز هویت
// ============================================================================
public class LoginModel : PageModel
{
    private readonly DemoUserStore _users;

    public LoginModel(DemoUserStore users)
    {
        _users = users;
    }

    [BindProperty]
    public LoginInput Input { get; set; } = new();

    // آدرس بازگشت (اگر کاربر از صفحه محافظت‌شده به اینجا هدایت شده باشد)
    [BindProperty(SupportsGet = true)]
    public string? ReturnUrl { get; set; }

    public class LoginInput
    {
        [Required(ErrorMessage = "نام کاربری را وارد کنید.")]
        [Display(Name = "نام کاربری")]
        public string UserName { get; set; } = string.Empty;

        [Required(ErrorMessage = "رمز عبور را وارد کنید.")]
        [DataType(DataType.Password)]
        [Display(Name = "رمز عبور")]
        public string Password { get; set; } = string.Empty;
    }

    public IActionResult OnGet()
    {
        // اگر کاربر قبلاً وارد شده، نیازی به فرم ورود نیست.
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
            // خطای عمومی (نه مشخص کردن اینکه نام کاربری اشتباه است یا رمز)
            ModelState.AddModelError(string.Empty, "نام کاربری یا رمز عبور اشتباه است.");
            return Page();
        }

        // ساخت Claimها و کوکی احراز هویت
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
            new AuthenticationProperties { IsPersistent = true });

        // فقط به آدرس‌های داخلی سایت هدایت می‌شویم (جلوگیری از Open Redirect)
        if (!string.IsNullOrEmpty(ReturnUrl) && Url.IsLocalUrl(ReturnUrl))
        {
            return LocalRedirect(ReturnUrl);
        }

        return RedirectToPage("/Index");
    }
}
