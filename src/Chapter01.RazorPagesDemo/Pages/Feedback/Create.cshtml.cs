using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorPagesDemo.InputModels;

namespace RazorPagesDemo.Pages.Feedback;

// ============================================================================
// Sessions 16 and 17: Model Binding and ModelState management in the feedback form
//   - The form is submitted with POST and fields are bound to input using [BindProperty].
//   - DataAnnotations and IValidatableObject validation runs automatically.
//   - The validation result is stored in ModelState.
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
        // Session 17: Check the validation result
        if (!ModelState.IsValid)
        {
            // If there is an error, we re-display the same page with error messages.
            return Page();
        }

        // Example of adding a manual error (server-side) to ModelState
        // (for example, after checking the database or another service)
        if (string.Equals(Input.FullName.Trim(), "تست", StringComparison.OrdinalIgnoreCase))
        {
            ModelState.AddModelError(nameof(Input.FullName), "این نام مجاز نیست (خطای سمت سرور).");
            return Page();
        }

        SuccessMessage = $"ممنون {Input.FullName} عزیز! پیام شما دریافت شد. امتیاز ثبت‌شده: {Input.Rating} از ۵";
        return RedirectToPage(); // PRG pattern: Redirect after Post
    }
}
