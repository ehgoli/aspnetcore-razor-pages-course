using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RazorPagesDemo.Data;
using RazorPagesDemo.Models;

namespace RazorPagesDemo.Pages.Requests;

// ============================================================================
// Session 26 (supplement): Display submitted requests
// This page is configured in Program.cs via conventions with AuthorizeFilter and PageAuditFilter
// (Sessions 28 to 31).
// ============================================================================
public class IndexModel : PageModel
{
    private readonly AppDbContext _db;

    public IndexModel(AppDbContext db)
    {
        _db = db;
    }

    public List<SupportRequest> Requests { get; private set; } = [];

    public async Task OnGetAsync()
    {
        Requests = await _db.SupportRequests
            .AsNoTracking()
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }
}
