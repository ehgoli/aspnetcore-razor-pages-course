using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TicketingSystem.Data;
using TicketingSystem.InputModels;
using TicketingSystem.Models;

namespace TicketingSystem.Pages.Tickets;

// ============================================================================
// Session 9: Edit a ticket
//   - An agent/admin can edit any ticket.
//   - A regular user can only edit their own tickets, and only while they are not closed.
//   - Otherwise Forbid (status code 403) is returned.
// ============================================================================
public class EditModel : BasePageModel
{
    private readonly AppDbContext _db;

    public EditModel(AppDbContext db)
    {
        _db = db;
    }

    [BindProperty]
    public TicketInputModel Input { get; set; } = new();

    public Ticket Ticket { get; private set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var ticket = await _db.Tickets.FindAsync(id);
        if (ticket is null)
        {
            return NotFound();
        }

        if (!CanEdit(ticket))
        {
            return Forbid();
        }

        Ticket = ticket;
        Input = new TicketInputModel
        {
            Title = ticket.Title,
            Description = ticket.Description,
            Category = ticket.Category,
            Priority = ticket.Priority
        };

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var ticket = await _db.Tickets.FindAsync(id);
        if (ticket is null)
        {
            return NotFound();
        }

        if (!CanEdit(ticket))
        {
            return Forbid();
        }

        Ticket = ticket;

        if (!ModelState.IsValid)
        {
            return Page();
        }

        ticket.Title = Input.Title.Trim();
        ticket.Description = Input.Description.Trim();
        ticket.Category = Input.Category;
        ticket.Priority = Input.Priority;
        ticket.UpdatedAt = DateTime.Now;

        await _db.SaveChangesAsync();

        TempData["Toast"] = "تیکت با موفقیت ویرایش شد.";
        return RedirectToPage("Details", new { id = ticket.Id });
    }

    private bool CanEdit(Ticket ticket)
    {
        if (IsStaff)
        {
            return true;
        }

        return ticket.CreatedBy == UserName && ticket.Status != TicketStatus.Closed;
    }
}
