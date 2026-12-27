using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RazorPagesDemo.Data;

namespace RazorPagesDemo.Areas.Admin.Pages;

// ============================================================================
// Session 15: Area pages — folder structure: Areas/Admin/Pages
//   URL of this page: /Admin  or  /Admin/Index
// Session 31: With the [Authorize(Roles = "Admin")] attribute, only admins can access this page.
//   A regular user (User role) is redirected to the AccessDenied page with code 403.
// ============================================================================
[Authorize(Roles = "Admin")]
public class IndexModel : PageModel
{
    private readonly AppDbContext _db;

    public IndexModel(AppDbContext db)
    {
        _db = db;
    }

    public int ProductCount { get; private set; }
    public int RequestCount { get; private set; }
    public int OutOfStockCount { get; private set; }

    public async Task OnGetAsync()
    {
        ProductCount = await _db.Products.CountAsync();
        RequestCount = await _db.SupportRequests.CountAsync();
        OutOfStockCount = await _db.Products.CountAsync(p => p.Stock == 0);
    }
}
