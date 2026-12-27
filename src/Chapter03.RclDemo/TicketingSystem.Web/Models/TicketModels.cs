using System.ComponentModel.DataAnnotations;

namespace TicketingSystem.Models;

// Ticket status
public enum TicketStatus
{
    Open = 1,           // Open / New
    InProgress = 2,     // In progress
    WaitingForUser = 3, // Waiting for the user's reply
    Closed = 4          // Closed
}

// Ticket priority
public enum TicketPriority
{
    Low = 1,
    Medium = 2,
    High = 3,
    Critical = 4
}

// Ticket category
public enum TicketCategory
{
    Technical = 1,  // Technical
    Financial = 2,  // Financial
    Account = 3,    // Account
    General = 4     // General
}

// ============================================================================
// Session 2: Ticket (the system's main entity)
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

    // Username of the creator (for ticket ownership checks)
    public string CreatedBy { get; set; } = string.Empty;

    // Display name of the creator (for display in the UI)
    public string CreatedByName { get; set; } = string.Empty;

    // Username of the agent the ticket is assigned to (optional)
    public string? AssignedTo { get; set; }

    // Replies and correspondence related to the ticket
    public List<TicketReply> Replies { get; set; } = [];
}

// ============================================================================
// Session 2: Reply or internal note on a ticket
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

    // Display name of the reply author
    [Display(Name = "نویسنده")]
    public string Author { get; set; } = string.Empty;

    // Username of the reply author
    public string AuthorUserName { get; set; } = string.Empty;

    // Internal notes are only shown to Admin and Agent users
    public bool IsInternalNote { get; set; }

    [Display(Name = "تاریخ پاسخ")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}

// Persian display strings for enum values on pages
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
