using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TicketingSystem.Data;
using TicketingSystem.Models;

namespace TicketingSystem.Pages.Tickets;

// ============================================================================
// Session 10: Delete a ticket (system admin only)
//   - The delete page follows a two-step pattern: GET shows the confirmation, POST performs the actual deletion.
//   - Authorize(Roles = "Admin") sends regular users/agents to AccessDenied (403).
//   - The ticket's replies are deleted along with the ticket due to Cascade Delete in the DbContext.
// ============================================================================
[Authorize(Roles = "Admin")]
public class DeleteModel : BasePageModel
{
    private readonly AppDbContext _db;

    public DeleteModel(AppDbContext db)
    {
        _db = db;
    }

    public Ticket Ticket { get; private set; } = default!;
    public int ReplyCount { get; private set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var ticket = await _db.Tickets
            .Include(t => t.Replies)
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id);

        if (ticket is null)
        {
            return NotFound();
        }

        Ticket = ticket;
        ReplyCount = ticket.Replies.Count;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var ticket = await _db.Tickets.FindAsync(id);
        if (ticket is null)
        {
            return NotFound();
        }

        _db.Tickets.Remove(ticket);
        await _db.SaveChangesAsync();

        TempData["Toast"] = $"تیکت «{ticket.Title}» حذف شد.";
        return RedirectToPage("Index");
    }
}
