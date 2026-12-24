using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorPagesDemo.InputModels;

namespace RazorPagesDemo.Pages.Feedback;

// ============================================================================
// جلسات ۱۶ و ۱۷: Model Binding و مدیریت ModelState در فرم بازخورد
//   - فرم با متد POST ارسال می‌شود و فیلدها با [BindProperty] به Input متصل می‌شوند.
//   - اعتبارسنجی DataAnnotations و IValidatableObject به‌صورت خودکار اجرا می‌شود.
//   - نتیجه اعتبارسنجی در ModelState قرار می‌گیرد.
// ============================================================================
public class CreateModel : PageModel
{
    [BindProperty]
    public FeedbackInputModel Input { get; set; } = new();

    [TempData]
    public string? SuccessMessage { get; set; }

    public void OnGet()
    {
    }

    public IActionResult OnPost()
    {
        // جلسه ۱۷: بررسی نتیجه اعتبارسنجی
        if (!ModelState.IsValid)
        {
            // اگر خطایی وجود دارد، همان صفحه را با پیام‌های خطا دوباره نمایش می‌دهیم.
            return Page();
        }

        // نمونه‌ای از افزودن خطای دستی (سمت سرور) به ModelState
        // (مثلاً بعد از بررسی در دیتابیس یا یک سرویس دیگر)
        if (string.Equals(Input.FullName.Trim(), "تست", StringComparison.OrdinalIgnoreCase))
        {
            ModelState.AddModelError(nameof(Input.FullName), "این نام مجاز نیست (خطای سمت سرور).");
            return Page();
        }

        SuccessMessage = $"ممنون {Input.FullName} عزیز! پیام شما دریافت شد. امتیاز ثبت‌شده: {Input.Rating} از ۵";
        return RedirectToPage(); // الگوی PRG: Redirect after Post
    }
}
