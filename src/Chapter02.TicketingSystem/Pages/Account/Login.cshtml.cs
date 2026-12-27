using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TicketingSystem.InputModels;
using TicketingSystem.Services;

namespace TicketingSystem.Pages.Account;

// ============================================================================
// Session 4: User sign-in with Cookie Authentication
//   - Demo users are loaded from DemoUserStore (admin / agent / user / reza)
//   - After a successful sign-in, the Name, NameIdentifier, and Role claims are created.
//   - In Program.cs, the Login page is open to guests via a convention.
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
            // Generic error: we do not reveal whether the username or the password is wrong (security practice)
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

        // Prevent open redirects: only local URLs on this site are allowed.
        if (!string.IsNullOrEmpty(ReturnUrl) && Url.IsLocalUrl(ReturnUrl))
        {
            return LocalRedirect(ReturnUrl);
        }

        return RedirectToPage("/Index");
    }
}
