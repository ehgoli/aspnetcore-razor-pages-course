using System.ComponentModel.DataAnnotations;

namespace TicketingSystem.InputModels;

// ============================================================================
// Session 9: Input model for the ticket reply form (on the Tickets/Details page)
// ============================================================================
public class ReplyInputModel
{
    [Required(ErrorMessage = "متن پاسخ را وارد کنید.")]
    [StringLength(1500, MinimumLength = 2, ErrorMessage = "متن پاسخ باید بین ۲ تا ۱۵۰۰ کاراکتر باشد.")]
    [Display(Name = "متن پاسخ")]
    public string Message { get; set; } = string.Empty;

    // Internal notes are only meaningful for agents and admins (checked in the Handler)
    [Display(Name = "یادداشت داخلی (فقط قابل مشاهده توسط کارشناسان و مدیر)")]
    public bool IsInternalNote { get; set; }
}
