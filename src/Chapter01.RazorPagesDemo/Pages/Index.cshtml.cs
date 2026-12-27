using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RazorPagesDemo.Data;

namespace RazorPagesDemo.Pages;

// ============================================================================
// Session 5: PageModel of the home page
// The C# code for each page lives in a file next to it with the .cshtml.cs extension.
// ============================================================================
public class IndexModel : PageModel
{
    private readonly AppDbContext _db;

    // Sessions 1 and 20: Dependency Injection in the PageModel constructor
    public IndexModel(AppDbContext db)
    {
        _db = db;
    }

    public int ProductCount { get; private set; }
    public int RequestCount { get; private set; }

    // Session 6: Default handler for GET requests
    public async Task OnGetAsync()
    {
        ProductCount = await _db.Products.CountAsync();
        RequestCount = await _db.SupportRequests.CountAsync();
    }
}
