using System.ComponentModel.DataAnnotations;

namespace TicketingSystem.InputModels;

// ============================================================================
// جلسه ۹: مدل ورودی فرم پاسخ به تیکت (در صفحه Tickets/Details)
// ============================================================================
public class ReplyInputModel
{
    [Required(ErrorMessage = "متن پاسخ را وارد کنید.")]
    [StringLength(1500, MinimumLength = 2, ErrorMessage = "متن پاسخ باید بین ۲ تا ۱۵۰۰ کاراکتر باشد.")]
    [Display(Name = "متن پاسخ")]
    public string Message { get; set; } = string.Empty;

    // یادداشت داخلی فقط برای کارشناس و مدیر معنا دارد (در Handler بررسی می‌شود)
    [Display(Name = "یادداشت داخلی (فقط قابل مشاهده توسط کارشناسان و مدیر)")]
    public bool IsInternalNote { get; set; }
}
