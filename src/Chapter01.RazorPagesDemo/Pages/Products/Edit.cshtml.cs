using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorPagesDemo.Data;
using RazorPagesDemo.Models;

namespace RazorPagesDemo.Pages.Products;

// ============================================================================
// Session 24: Edit product (Update)
//   - OnGet: Find the product by route ID and display the form
//   - OnPost: Secure update with TryUpdateModelAsync (only allowed fields)
// ============================================================================
public class EditModel : PageModel
{
    private readonly AppDbContext _db;

    public EditModel(AppDbContext db)
    {
        _db = db;
    }

    [BindProperty]
    public Product Product { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product is null)
        {
            return NotFound();
        }

        Product = product;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product is null)
        {
            return NotFound();
        }

        // Session 24: Instead of binding directly to the entity, only these few fields are allowed to be updated.
        // This prevents Overposting (e.g., a user tampering with CreatedAt or Id).
        if (await TryUpdateModelAsync(
                product,
                nameof(Product),
                p => p.Name, p => p.Category, p => p.Price, p => p.Stock, p => p.Description))
        {
            await _db.SaveChangesAsync();
            TempData["Toast"] = $"محصول «{product.Name}» با موفقیت ویرایش شد.";
            return RedirectToPage("Details", new { id });
        }

        // Validation failed; we display the same form with the entered values and error messages.
        Product.Id = id;
        return Page();
    }
}
