using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TicketingSystem.Data;
using TicketingSystem.InputModels;
using TicketingSystem.Models;

namespace TicketingSystem.Pages.Tickets;

// ============================================================================
// Session 7: Ticket details + correspondence + multiple handlers on one page
//   Handlers on this page:
//     OnPostReplyAsync        → Submit a reply or internal note (user, agent, admin)
//     OnPostChangeStatusAsync → Change status and assign the ticket (agent and admin only)
//   Access control: regular users only see their own tickets; otherwise Forbid (403).
//   Internal notes (IsInternalNote) are never shown to regular users.
// ============================================================================
public class DetailsModel : BasePageModel
{
    private readonly AppDbContext _db;

    public DetailsModel(AppDbContext db)
    {
        _db = db;
    }

    public Ticket Ticket { get; private set; } = default!;

    // Replies that the current user is allowed to see
    public List<TicketReply> VisibleReplies { get; private set; } = [];

    [BindProperty]
    public ReplyInputModel ReplyInput { get; set; } = new();

    [TempData]
    public string? Toast { get; set; }

    // For use in the View: is the current user an agent or an admin?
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

    // Handler 1: Submit a new reply (or an internal note for agent/admin)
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

        // A regular user cannot post an internal note even if they tamper with the internal note field.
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

        // Update the status based on who replied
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

    // Handler 2: Change ticket status and assignment (agent and admin only)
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

        // This page has multiple forms; validation errors from the "Reply" form (ReplyInput) must not
        // affect the "Change Status" form. Since this Handler's parameter values have already been bound,
        // we clear ModelState and perform validation ourselves.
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
