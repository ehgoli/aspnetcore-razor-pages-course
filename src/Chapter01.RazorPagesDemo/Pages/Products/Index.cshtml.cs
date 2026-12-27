using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RazorPagesDemo.Data;
using RazorPagesDemo.Models;

namespace RazorPagesDemo.Pages.Products;

// ============================================================================
// Session 21: Display the product list (Read from CRUD)
// Session 23: Search and filter with Query String and Model Binding
//   Sample URL: /Products?Search=book&Category=book
// ============================================================================
public class IndexModel : PageModel
{
    private readonly AppDbContext _db;

    public IndexModel(AppDbContext db)
    {
        _db = db;
    }

    // SupportsGet = true means these properties are also populated from the Query String.
    [BindProperty(SupportsGet = true)]
    [Display(Name = "جست‌وجو")]
    public string? Search { get; set; }

    [BindProperty(SupportsGet = true)]
    [Display(Name = "دسته‌بندی")]
    public string? Category { get; set; }

    public List<string> Categories { get; private set; } = [];

    public List<Product> Products { get; private set; } = [];

    public async Task OnGetAsync()
    {
        // Category list for the selection menu
        Categories = await _db.Products
            .Select(p => p.Category)
            .Distinct()
            .OrderBy(c => c)
            .ToListAsync();

        var query = _db.Products.AsNoTracking().AsQueryable();

        // Session 23: Apply search conditions based on values received from the Query String
        if (!string.IsNullOrWhiteSpace(Search))
        {
            var term = Search.Trim();
            query = query.Where(p => p.Name.Contains(term) || (p.Description != null && p.Description.Contains(term)));
        }

        if (!string.IsNullOrWhiteSpace(Category))
        {
            query = query.Where(p => p.Category == Category);
        }

        Products = await query
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
    }
}
