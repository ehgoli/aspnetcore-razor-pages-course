using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RazorPagesDemo.Data;
using RazorPagesDemo.Models;

namespace RazorPagesDemo.Pages.Products;

// ============================================================================
// جلسه ۲۱: نمایش فهرست محصولات (Read از CRUD)
// جلسه ۲۳: جست‌وجو و فیلتر با Query String و Model Binding
//   آدرس نمونه: /Products?Search=کتاب&Category=کتاب
// ============================================================================
public class IndexModel : PageModel
{
    private readonly AppDbContext _db;

    public IndexModel(AppDbContext db)
    {
        _db = db;
    }

    // SupportsGet = true یعنی این خاصیت‌ها از Query String هم پر می‌شوند.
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
        // لیست دسته‌بندی‌ها برای منوی انتخاب
        Categories = await _db.Products
            .Select(p => p.Category)
            .Distinct()
            .OrderBy(c => c)
            .ToListAsync();

        var query = _db.Products.AsNoTracking().AsQueryable();

        // جلسه ۲۳: اعمال شرط‌های جست‌وجو بر اساس مقادیر دریافتی از Query String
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
