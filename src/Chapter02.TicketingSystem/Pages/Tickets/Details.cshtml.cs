using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TicketingSystem.Data;
using TicketingSystem.InputModels;
using TicketingSystem.Models;

namespace TicketingSystem.Pages.Tickets;

// ============================================================================
// جلسه ۷: جزئیات تیکت + مکاتبات + چند Handler در یک صفحه
//   Handlerهای این صفحه:
//     OnPostReplyAsync        → ثبت پاسخ یا یادداشت داخلی (کاربر، کارشناس، مدیر)
//     OnPostChangeStatusAsync → تغییر وضعیت و ارجاع تیکت (فقط کارشناس و مدیر)
//   کنترل دسترسی: کاربر عادی فقط تیکت‌های خودش را می‌بیند؛ در غیر این صورت Forbid (۴۰۳).
//   یادداشت‌های داخلی (IsInternalNote) هرگز برای کاربر عادی نمایش داده نمی‌شوند.
// ============================================================================
public class DetailsModel : BasePageModel
{
    private readonly AppDbContext _db;

    public DetailsModel(AppDbContext db)
    {
        _db = db;
    }

    public Ticket Ticket { get; private set; } = default!;

    // پاسخ‌هایی که کاربر جاری اجازه دیدنشان را دارد
    public List<TicketReply> VisibleReplies { get; private set; } = [];

    [BindProperty]
    public ReplyInputModel ReplyInput { get; set; } = new();

    [TempData]
    public string? Toast { get; set; }

    // برای استفاده در View: آیا کاربر جاری کارشناس یا مدیر است؟
    public bool CanManage => IsStaff;

    public bool CanEdit => Ticket is not null && (IsStaff || (Ticket.CreatedBy == UserName && Ticket.Status != TicketStatus.Closed));

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var ticket = await FindTicketAsync(id);
        if (ticket is null)
        {
            return NotFound();
        }

        if (!CanView(ticket))
        {
            return Forbid();
        }

        Ticket = ticket;
        VisibleReplies = BuildVisibleReplies(ticket);
        return Page();
    }

    // Handler ۱: ثبت پاسخ جدید (یا یادداشت داخلی برای کارشناس/مدیر)
    public async Task<IActionResult> OnPostReplyAsync(int id)
    {
        var ticket = await FindTicketAsync(id);
        if (ticket is null)
        {
            return NotFound();
        }

        if (!CanView(ticket))
        {
            return Forbid();
        }

        // کاربر عادی حتی اگر فیلد یادداشت داخلی را دستکاری کند، نمی‌تواند یادداشت داخلی ثبت کند.
        if (!IsStaff)
        {
            ReplyInput.IsInternalNote = false;
        }

        if (ticket.Status == TicketStatus.Closed)
        {
            ModelState.AddModelError(string.Empty, "این تیکت بسته شده است؛ برای ثبت پاسخ ابتدا وضعیت آن را تغییر دهید.");
        }

        if (!ModelState.IsValid)
        {
            Ticket = ticket;
            VisibleReplies = BuildVisibleReplies(ticket);
            return Page();
        }

        var reply = new TicketReply
        {
            TicketId = ticket.Id,
            Message = ReplyInput.Message.Trim(),
            Author = DisplayName,
            AuthorUserName = UserName,
            IsInternalNote = ReplyInput.IsInternalNote,
            CreatedAt = DateTime.Now
        };

        _db.TicketReplies.Add(reply);

        // به‌روزرسانی وضعیت بر اساس پاسخ‌دهنده
        if (IsStaff && !reply.IsInternalNote && ticket.Status == TicketStatus.Open)
        {
            ticket.Status = TicketStatus.InProgress;
        }
        else if (!IsStaff && ticket.Status == TicketStatus.WaitingForUser)
        {
            ticket.Status = TicketStatus.InProgress;
        }

        ticket.UpdatedAt = DateTime.Now;
        await _db.SaveChangesAsync();

        Toast = reply.IsInternalNote ? "یادداشت داخلی ثبت شد (برای کاربر عادی نمایش داده نمی‌شود)." : "پاسخ شما ثبت شد.";
        return RedirectToPage(new { id });
    }

    // Handler ۲: تغییر وضعیت و ارجاع تیکت (فقط کارشناس و مدیر)
    public async Task<IActionResult> OnPostChangeStatusAsync(int id, TicketStatus status, string? assignedTo)
    {
        var ticket = await FindTicketAsync(id);
        if (ticket is null)
        {
            return NotFound();
        }

        if (!CanView(ticket))
        {
            return Forbid();
        }

        if (!IsStaff)
        {
            return Forbid();
        }

        // این صفحه چند فرم دارد؛ خطاهای اعتبارسنجی فرم «پاسخ» (ReplyInput) نباید روی فرم
        // «تغییر وضعیت» اثر بگذارد. چون مقادیر پارامترهای همین Handler قبلاً Binding شده‌اند،
        // ModelState را پاک می‌کنیم و اعتبارسنجی را خودمان انجام می‌دهیم.
        ModelState.Clear();

        if (!Enum.IsDefined(typeof(TicketStatus), status))
        {
            ModelState.AddModelError(string.Empty, "وضعیت انتخاب‌شده معتبر نیست.");
        }

        string? normalizedAssignee = string.IsNullOrWhiteSpace(assignedTo) ? null : assignedTo.Trim();
        if (normalizedAssignee is not null && normalizedAssignee is not ("agent" or "admin"))
        {
            ModelState.AddModelError(string.Empty, "کاربر ارجاع‌شونده معتبر نیست.");
        }

        if (!ModelState.IsValid)
        {
            Ticket = ticket;
            VisibleReplies = BuildVisibleReplies(ticket);
            return Page();
        }

        ticket.Status = status;
        ticket.AssignedTo = normalizedAssignee;
        ticket.UpdatedAt = DateTime.Now;
        await _db.SaveChangesAsync();

        Toast = "وضعیت و ارجاع تیکت به‌روزرسانی شد.";
        return RedirectToPage(new { id });
    }

    private Task<Ticket?> FindTicketAsync(int id)
    {
        return _db.Tickets
            .Include(t => t.Replies)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    private bool CanView(Ticket ticket)
    {
        return IsStaff || ticket.CreatedBy == UserName;
    }

    private List<TicketReply> BuildVisibleReplies(Ticket ticket)
    {
        return ticket.Replies
            .Where(r => IsStaff || !r.IsInternalNote)
            .OrderBy(r => r.CreatedAt)
            .ToList();
    }
}
