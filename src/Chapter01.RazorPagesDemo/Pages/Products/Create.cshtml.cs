using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorPagesDemo.Data;
using RazorPagesDemo.Models;

namespace RazorPagesDemo.Pages.Products;

// ============================================================================
// Session 24: Adding a new product (Create)
//   - OnGet: Display an empty form
//   - OnPost: Receive form data (Model Binding) → validate (ModelState) → save to database
// ============================================================================
public class CreateModel : PageModel
{
    private readonly AppDbContext _db;

    public CreateModel(AppDbContext db)
    {
        _db = db;
    }

    [BindProperty]
    public Product Product { get; set; } = new();

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        // Session 17: Automatic validation based on DataAnnotations
        if (!ModelState.IsValid)
        {
            return Page();
        }

        Product.CreatedAt = DateTime.Now;
        _db.Products.Add(Product);
        await _db.SaveChangesAsync();

        // Session 12: Success message with TempData (read after Redirect)
        TempData["Toast"] = $"محصول «{Product.Name}» با موفقیت اضافه شد.";

        // PRG pattern: After a successful POST, redirect to that product's details page
        return RedirectToPage("Details", new { id = Product.Id });
    }
}
