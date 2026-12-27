using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TicketingSystem.Data;
using TicketingSystem.Models;

namespace TicketingSystem.Pages;

// ============================================================================
// Session 3: Project dashboard
//   - For guests: introduction page and sign-in link
//   - For regular users: stats and their own tickets
//   - For agents and admins: stats and all users' tickets
// ============================================================================
public class IndexModel : BasePageModel
{
    private readonly AppDbContext _db;

    public IndexModel(AppDbContext db)
    {
        _db = db;
    }

    public int TotalCount { get; private set; }
    public int OpenCount { get; private set; }
    public int InProgressCount { get; private set; }
    public int ClosedCount { get; private set; }
    public List<Ticket> RecentTickets { get; private set; } = [];

    public async Task OnGetAsync()
    {
        if (!IsAuthenticated)
        {
            return;
        }

        var query = _db.Tickets.AsNoTracking().AsQueryable();

        // Regular users only see their own tickets; agents and admins see all of them.
        if (!IsStaff)
        {
            query = query.Where(t => t.CreatedBy == UserName);
        }

        TotalCount = await query.CountAsync();
        OpenCount = await query.CountAsync(t => t.Status == TicketStatus.Open);
        InProgressCount = await query.CountAsync(t =>
            t.Status == TicketStatus.InProgress || t.Status == TicketStatus.WaitingForUser);
        ClosedCount = await query.CountAsync(t => t.Status == TicketStatus.Closed);

        RecentTickets = await query
            .Include(t => t.Replies)
            .OrderByDescending(t => t.UpdatedAt)
            .Take(5)
            .ToListAsync();
    }
}
