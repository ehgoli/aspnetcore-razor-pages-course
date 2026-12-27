using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorPagesDemo.Services;

namespace RazorPagesDemo.Pages.Account;

// ============================================================================
// Session 18: Client-side validation (Remote Validation) with PageRemoteAttribute
// When the user enters a username in the form, jQuery Validation sends
// a POST request to the specified handler (CheckUserName) without submitting the whole form, asking if the name is available.
// ============================================================================
public class RegisterModel : PageModel
{
    private readonly DemoUserStore _users;

    public RegisterModel(DemoUserStore users)
    {
        _users = users;
    }

    // Session 18: The username is defined directly on the PageModel so that the sent field name
    // matches the handler parameter (userName).
    [BindProperty]
    [Required(ErrorMessage = "نام کاربری را وارد کنید.")]
    [StringLength(20, MinimumLength = 3, ErrorMessage = "نام کاربری باید بین ۳ تا ۲۰ کاراکتر باشد.")]
    [RegularExpression("^[a-zA-Z0-9_]+$", ErrorMessage = "فقط حروف انگلیسی، عدد و زیرخط (_) مجاز است.")]
    [Display(Name = "نام کاربری")]
    [PageRemote(
        ErrorMessage = "این نام کاربری قبلاً رزرو شده است.",
        PageHandler = "CheckUserName",
        HttpMethod = "post",
        AdditionalFields = "__RequestVerificationToken")]
    public string UserName { get; set; } = string.Empty;

    [BindProperty]
    [Required(ErrorMessage = "نام نمایشی را وارد کنید.")]
    [StringLength(50, MinimumLength = 3)]
    [Display(Name = "نام نمایشی")]
    public string DisplayName { get; set; } = string.Empty;

    [BindProperty]
    [Required(ErrorMessage = "ایمیل را وارد کنید.")]
    [EmailAddress(ErrorMessage = "فرمت ایمیل معتبر نیست.")]
    [Display(Name = "ایمیل")]
    public string Email { get; set; } = string.Empty;

    [BindProperty]
    [Required(ErrorMessage = "رمز عبور را وارد کنید.")]
    [StringLength(30, MinimumLength = 6, ErrorMessage = "رمز عبور باید حداقل ۶ کاراکتر باشد.")]
    [DataType(DataType.Password)]
    [Display(Name = "رمز عبور")]
    public string Password { get; set; } = string.Empty;

    [BindProperty]
    [Required(ErrorMessage = "تکرار رمز عبور را وارد کنید.")]
    [Compare(nameof(Password), ErrorMessage = "رمز عبور و تکرار آن یکسان نیستند.")]
    [DataType(DataType.Password)]
    [Display(Name = "تکرار رمز عبور")]
    public string ConfirmPassword { get; set; } = string.Empty;

    [TempData]
    public string? SuccessMessage { get; set; }

    public void OnGet()
    {
    }

    public IActionResult OnPost()
    {
        // Full server-side validation (including the Compare rule and PageRemote)
        if (!ModelState.IsValid)
        {
            return Page();
        }

        // This demo does not perform real registration; we just want to see PageRemote in action.
        SuccessMessage = $"نام کاربری «{UserName}» آزاد است و همه فیلدها معتبر هستند. (این صفحه فقط دموی PageRemote است)";
        return RedirectToPage();
    }

    // The handler that PageRemote calls to check the username online.
    // Method name: OnPost + PageHandler name → OnPostCheckUserName
    // Return value: true means the value is valid; false means an error (the ErrorMessage is displayed).
    public JsonResult OnPostCheckUserName(string userName)
    {
        var isAvailable = !_users.IsUserNameTaken(userName ?? string.Empty);
        return new JsonResult(isAvailable);
    }
}
