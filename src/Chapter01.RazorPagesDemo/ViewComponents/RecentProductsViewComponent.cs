using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RazorPagesDemo.Data;

namespace RazorPagesDemo.ViewComponents;

// ============================================================================
// Session 13: View Component for displaying the newest products
// Difference from a Partial View:
//   - A Partial View is just an HTML fragment and gets its data from the page.
//   - A View Component has its own logic and data fetching and can take dependencies (DI).
// The default view of this View Component is located at this path:
//   Pages/Shared/Components/RecentProducts/Default.cshtml
// ============================================================================
public class RecentProductsViewComponent : ViewComponent
{
    private readonly AppDbContext _db;

    public RecentProductsViewComponent(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IViewComponentResult> InvokeAsync(int count = 4)
    {
        var products = await _db.Products
            .AsNoTracking()
            .OrderByDescending(p => p.CreatedAt)
            .Take(count)
            .ToListAsync();

        // The default View() means the Default.cshtml view in the Components/RecentProducts folder
        return View(products);
    }
}
