using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RazorPagesDemo.Data;
using RazorPagesDemo.Models;

namespace RazorPagesDemo.Pages.Products;

// ============================================================================
// Session 8: Custom route with an input parameter — @page "{id:int}" in the cshtml file
//   URL: /Products/Details/5
//   The value {id:int} is passed as the id parameter to the handler.
// Session 22: If no product exists with this ID, NotFound() is returned (code 404).
// ============================================================================
public class DetailsModel : PageModel
{
    private readonly AppDbContext _db;

    public DetailsModel(AppDbContext db)
    {
        _db = db;
    }

    public Product? Product { get; private set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        Product = await _db.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id);

        if (Product is null)
        {
            // Sessions 22 and 32: Status code 404 and displaying the custom page via UseStatusCodePagesWithReExecute
            return NotFound();
        }

        return Page();
    }
}
