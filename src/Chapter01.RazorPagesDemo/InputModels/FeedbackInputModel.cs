using System.ComponentModel.DataAnnotations;

namespace RazorPagesDemo.InputModels;

// ============================================================================
// Sessions 16 and 17: Input model for the feedback form
// Note: Instead of binding directly to the database entity, we use an Input Model
// so that only the form's required fields can be submitted (preventing Overposting).
// ============================================================================
public class FeedbackInputModel : IValidatableObject
{
    [Required(ErrorMessage = "نام خود را وارد کنید.")]
    [StringLength(60, MinimumLength = 3, ErrorMessage = "نام باید بین ۳ تا ۶۰ کاراکتر باشد.")]
    [Display(Name = "نام و نام خانوادگی")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "ایمیل را وارد کنید.")]
    [EmailAddress(ErrorMessage = "فرمت ایمیل معتبر نیست.")]
    [Display(Name = "ایمیل")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "موضوع را انتخاب کنید.")]
    [Display(Name = "موضوع")]
    public string Subject { get; set; } = "پیشنهاد";

    [Range(1, 5, ErrorMessage = "امتیاز باید بین ۱ تا ۵ باشد.")]
    [Display(Name = "امتیاز به دوره")]
    public int Rating { get; set; } = 5;

    [Required(ErrorMessage = "متن پیام را وارد کنید.")]
    [StringLength(500, MinimumLength = 10, ErrorMessage = "پیام باید بین ۱۰ تا ۵۰۰ کاراکتر باشد.")]
    [Display(Name = "متن پیام")]
    public string Message { get; set; } = string.Empty;

    [Range(typeof(bool), "true", "true", ErrorMessage = "برای ارسال باید قوانین را بپذیرید.")]
    [Display(Name = "قوانین دوره را می‌پذیرم")]
    public bool AcceptRules { get; set; }

    // Custom validation at the whole-model level (IValidatableObject)
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!string.IsNullOrWhiteSpace(Message) &&
            Message.Contains("تبلیغات", StringComparison.OrdinalIgnoreCase))
        {
            yield return new ValidationResult(
                "ارسال پیام‌های تبلیغاتی مجاز نیست.",
                [nameof(Message)]);
        }
    }
}
