using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RazorPagesDemo.Data;
using RazorPagesDemo.Models;

namespace RazorPagesDemo.Pages;

// ============================================================================
// Session 13: Demonstrating Partial View, View Component, and Tag Helper on one page
// ============================================================================
public class PartialsDemoModel : PageModel
{
    private readonly AppDbContext _db;

    public PartialsDemoModel(AppDbContext db)
    {
        _db = db;
    }

    public List<Product> Products { get; private set; } = [];

    public async Task OnGetAsync()
    {
        Products = await _db.Products
            .AsNoTracking()
            .OrderBy(p => p.Id)
            .Take(3)
            .ToListAsync();
    }
}
