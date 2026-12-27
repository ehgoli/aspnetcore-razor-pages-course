using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TicketingSystem.Data;
using TicketingSystem.Models;

namespace TicketingSystem.Pages.Tickets;

// ============================================================================
// Session 5: Ticket list with search, filtering, pagination, and access control
//   - Regular users only see their own tickets.
//   - Agents and admins see all tickets.
//   - Filters are received via the query string and BindProperty(SupportsGet = true).
//   - This page is equipped with TicketActivityFilter via a convention in Program.cs.
// ============================================================================
public class IndexModel : BasePageModel
{
    private const int PageSize = 5;

    private readonly AppDbContext _db;

    public IndexModel(AppDbContext db)
    {
        _db = db;
    }

    // Session 6: Filter values are read from the query string (SupportsGet = true)
    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    [BindProperty(SupportsGet = true)]
    public TicketStatus? Status { get; set; }

    [BindProperty(SupportsGet = true)]
    public TicketPriority? Priority { get; set; }

    [BindProperty(SupportsGet = true)]
    public int PageNumber { get; set; } = 1;

    public List<Ticket> Tickets { get; private set; } = [];
    public int TotalCount { get; private set; }
    public int TotalPages { get; private set; }

    public async Task OnGetAsync()
    {
        // 1) Start the query: always AsNoTracking since this is read-only
        var query = _db.Tickets.AsNoTracking().AsQueryable();

        // 2) Restrict by role: regular users only see their own tickets
        if (!IsStaff)
        {
            query = query.Where(t => t.CreatedBy == UserName);
        }

        // 3) Search in title and description (and ticket ID if a number is entered)
        if (!string.IsNullOrWhiteSpace(Search))
        {
            var term = Search.Trim();
            if (int.TryParse(term, out var ticketId))
            {
                query = query.Where(t =>
                    t.Id == ticketId ||
                    t.Title.Contains(term) ||
                    t.Description.Contains(term));
            }
            else
            {
                query = query.Where(t =>
                    t.Title.Contains(term) ||
                    t.Description.Contains(term));
            }
        }

        // 4) Filter by status and priority
        if (Status.HasValue)
        {
            query = query.Where(t => t.Status == Status.Value);
        }

        if (Priority.HasValue)
        {
            query = query.Where(t => t.Priority == Priority.Value);
        }

        // 5) Calculate the total count and number of pages
        TotalCount = await query.CountAsync();
        TotalPages = (int)Math.Ceiling(TotalCount / (double)PageSize);

        // If the page number is out of range, clamp it.
        if (PageNumber < 1)
        {
            PageNumber = 1;
        }
        else if (TotalPages > 0 && PageNumber > TotalPages)
        {
            PageNumber = TotalPages;
        }

        // 6) Fetch that page (Skip/Take)
        Tickets = await query
            .Include(t => t.Replies)
            .OrderByDescending(t => t.UpdatedAt)
            .Skip((PageNumber - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync();
    }
}
