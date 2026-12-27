using System.ComponentModel.DataAnnotations;

namespace RazorPagesDemo.Models;

// Support request priority (Session 26: multi-step form)
public enum RequestPriority
{
    Low = 1,
    Medium = 2,
    High = 3
}

// Request status
public enum RequestStatus
{
    Pending = 1,
    InProgress = 2,
    Done = 3
}

// ============================================================================
// Session 26: Support request submitted through the multi-step form.
// ============================================================================
public class SupportRequest
{
    public int Id { get; set; }

    [Required(ErrorMessage = "عنوان درخواست را وارد کنید.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "عنوان باید بین ۳ تا ۱۰۰ کاراکتر باشد.")]
    [Display(Name = "عنوان درخواست")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "دسته‌بندی را وارد کنید.")]
    [StringLength(50)]
    [Display(Name = "دسته‌بندی")]
    public string Category { get; set; } = string.Empty;

    [Display(Name = "اولویت")]
    public RequestPriority Priority { get; set; } = RequestPriority.Medium;

    [Required(ErrorMessage = "شرح درخواست را وارد کنید.")]
    [StringLength(1000, MinimumLength = 10, ErrorMessage = "شرح درخواست باید بین ۱۰ تا ۱۰۰۰ کاراکتر باشد.")]
    [Display(Name = "شرح درخواست")]
    public string Description { get; set; } = string.Empty;

    [Display(Name = "وضعیت")]
    public RequestStatus Status { get; set; } = RequestStatus.Pending;

    [Display(Name = "تاریخ ثبت")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    [Display(Name = "ثبت‌کننده")]
    public string CreatedBy { get; set; } = string.Empty;
}

// Persian display names for Enum values on pages (for better UI readability)
public static class RequestEnumExtensions
{
    public static string ToPersian(this RequestPriority priority) => priority switch
    {
        RequestPriority.Low => "کم",
        RequestPriority.Medium => "متوسط",
        RequestPriority.High => "زیاد",
        _ => priority.ToString()
    };

    public static string ToPersian(this RequestStatus status) => status switch
    {
        RequestStatus.Pending => "در انتظار بررسی",
        RequestStatus.InProgress => "در حال بررسی",
        RequestStatus.Done => "انجام شده",
        _ => status.ToString()
    };
}
