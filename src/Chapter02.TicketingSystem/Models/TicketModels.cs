using System.ComponentModel.DataAnnotations;

namespace TicketingSystem.Models;

// وضعیت تیکت
public enum TicketStatus
{
    Open = 1,           // باز / جدید
    InProgress = 2,     // در حال بررسی
    WaitingForUser = 3, // در انتظار پاسخ کاربر
    Closed = 4          // بسته شده
}

// اولویت تیکت
public enum TicketPriority
{
    Low = 1,
    Medium = 2,
    High = 3,
    Critical = 4
}

// دسته‌بندی تیکت
public enum TicketCategory
{
    Technical = 1,  // فنی
    Financial = 2,  // مالی
    Account = 3,    // حساب کاربری
    General = 4     // عمومی
}

// ============================================================================
// جلسه ۲: تیکت (موجودیت اصلی سیستم)
// ============================================================================
public class Ticket
{
    public int Id { get; set; }

    [Required(ErrorMessage = "عنوان تیکت را وارد کنید.")]
    [StringLength(120, MinimumLength = 5, ErrorMessage = "عنوان باید بین ۵ تا ۱۲۰ کاراکتر باشد.")]
    [Display(Name = "عنوان تیکت")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "شرح مشکل را وارد کنید.")]
    [StringLength(2000, MinimumLength = 10, ErrorMessage = "شرح مشکل باید بین ۱۰ تا ۲۰۰۰ کاراکتر باشد.")]
    [Display(Name = "شرح مشکل")]
    public string Description { get; set; } = string.Empty;

    [Display(Name = "دسته‌بندی")]
    public TicketCategory Category { get; set; } = TicketCategory.Technical;

    [Display(Name = "اولویت")]
    public TicketPriority Priority { get; set; } = TicketPriority.Medium;

    [Display(Name = "وضعیت")]
    public TicketStatus Status { get; set; } = TicketStatus.Open;

    [Display(Name = "تاریخ ثبت")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    [Display(Name = "آخرین به‌روزرسانی")]
    public DateTime UpdatedAt { get; set; } = DateTime.Now;

    // نام کاربری ثبت‌کننده (برای کنترل مالکیت تیکت)
    public string CreatedBy { get; set; } = string.Empty;

    // نام نمایشی ثبت‌کننده (برای نمایش در رابط کاربری)
    public string CreatedByName { get; set; } = string.Empty;

    // نام کاربری کارشناسی که تیکت به او ارجاع شده است (اختیاری)
    public string? AssignedTo { get; set; }

    // پاسخ‌ها و مکاتبات مرتبط با تیکت
    public List<TicketReply> Replies { get; set; } = [];
}

// ============================================================================
// جلسه ۲: پاسخ یا یادداشت داخلی روی تیکت
// ============================================================================
public class TicketReply
{
    public int Id { get; set; }

    public int TicketId { get; set; }
    public Ticket? Ticket { get; set; }

    [Required(ErrorMessage = "متن پاسخ را وارد کنید.")]
    [StringLength(1500, MinimumLength = 2, ErrorMessage = "متن پاسخ باید بین ۲ تا ۱۵۰۰ کاراکتر باشد.")]
    [Display(Name = "متن پاسخ")]
    public string Message { get; set; } = string.Empty;

    // نام نمایشی نویسنده پاسخ
    [Display(Name = "نویسنده")]
    public string Author { get; set; } = string.Empty;

    // نام کاربری نویسنده پاسخ
    public string AuthorUserName { get; set; } = string.Empty;

    // یادداشت داخلی فقط برای Admin و Agent نمایش داده می‌شود
    public bool IsInternalNote { get; set; }

    [Display(Name = "تاریخ پاسخ")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}

// نمایش فارسی مقادیر Enumها در صفحات
public static class TicketEnumExtensions
{
    public static string ToPersian(this TicketStatus status) => status switch
    {
        TicketStatus.Open => "باز",
        TicketStatus.InProgress => "در حال بررسی",
        TicketStatus.WaitingForUser => "در انتظار پاسخ کاربر",
        TicketStatus.Closed => "بسته شده",
        _ => status.ToString()
    };

    public static string ToPersian(this TicketPriority priority) => priority switch
    {
        TicketPriority.Low => "کم",
        TicketPriority.Medium => "متوسط",
        TicketPriority.High => "زیاد",
        TicketPriority.Critical => "بحرانی",
        _ => priority.ToString()
    };

    public static string ToPersian(this TicketCategory category) => category switch
    {
        TicketCategory.Technical => "فنی",
        TicketCategory.Financial => "مالی",
        TicketCategory.Account => "حساب کاربری",
        TicketCategory.General => "عمومی",
        _ => category.ToString()
    };
}
