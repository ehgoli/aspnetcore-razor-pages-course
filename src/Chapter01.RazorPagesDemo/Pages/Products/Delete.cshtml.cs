using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RazorPagesDemo.Data;
using RazorPagesDemo.Models;

namespace RazorPagesDemo.Pages.Products;

// ============================================================================
// جلسه ۲۵: پیاده‌سازی فرایند حذف (Delete)
//   - OnGet: نمایش صفحه تأیید حذف (هیچ چیزی حذف نمی‌شود)
//   - OnPost: حذف واقعی رکورد بعد از تأیید کاربر
// ============================================================================
public class DeleteModel : PageModel
{
    private readonly AppDbContext _db;

    public DeleteModel(AppDbContext db)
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
            return NotFound();
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product is null)
        {
            return NotFound();
        }

        _db.Products.Remove(product);
        await _db.SaveChangesAsync();

        TempData["Toast"] = $"محصول «{product.Name}» با موفقیت حذف شد.";
        return RedirectToPage("Index");
    }
}
