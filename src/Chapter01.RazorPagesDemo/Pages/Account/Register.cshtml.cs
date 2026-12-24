using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorPagesDemo.Services;

namespace RazorPagesDemo.Pages.Account;

// ============================================================================
// جلسه ۱۸: اعتبارسنجی سمت کاربر (Remote Validation) با PageRemoteAttribute
// وقتی کاربر نام کاربری را در فرم وارد می‌کند، jQuery Validation بدون ارسال کل فرم
// یک درخواست POST به Handler مشخص‌شده (CheckUserName) می‌فرستد و آزاد بودن نام را می‌پرسد.
// ============================================================================
public class RegisterModel : PageModel
{
    private readonly DemoUserStore _users;

    public RegisterModel(DemoUserStore users)
    {
        _users = users;
    }

    // جلسه ۱۸: نام کاربری مستقیماً روی PageModel تعریف شده تا نام فیلد ارسالی
    // با پارامتر Handler (userName) هم‌خوانی داشته باشد.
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
        // اعتبارسنجی کامل سمت سرور (شامل قانون Compare و PageRemote)
        if (!ModelState.IsValid)
        {
            return Page();
        }

        // در این دمو ثبت‌نام واقعی انجام نمی‌شود؛ فقط می‌خواهیم PageRemote را ببینیم.
        SuccessMessage = $"نام کاربری «{UserName}» آزاد است و همه فیلدها معتبر هستند. (این صفحه فقط دموی PageRemote است)";
        return RedirectToPage();
    }

    // Handler ای که PageRemote برای بررسی آنلاین نام کاربری صدا می‌زند.
    // نام متد: OnPost + نام PageHandler → OnPostCheckUserName
    // خروجی: true یعنی مقدار معتبر است؛ false یعنی خطا (پیام ErrorMessage نمایش داده می‌شود).
    public JsonResult OnPostCheckUserName(string userName)
    {
        var isAvailable = !_users.IsUserNameTaken(userName ?? string.Empty);
        return new JsonResult(isAvailable);
    }
}
