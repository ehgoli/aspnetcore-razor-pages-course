using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorPagesDemo.Data;
using RazorPagesDemo.Models;

namespace RazorPagesDemo.Pages.Products;

// ============================================================================
// جلسه ۲۴: ویرایش محصول (Update)
//   - OnGet: پیدا کردن محصول با شناسه مسیر و نمایش فرم
//   - OnPost: به‌روزرسانی امن با TryUpdateModelAsync (فقط فیلدهای مجاز)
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

        // جلسه ۲۴: به‌جای Bind مستقیم به موجودیت، فقط همین چند فیلد مجاز به‌روزرسانی می‌شوند.
        // این کار جلوی Overposting (مثلاً دستکاری CreatedAt یا Id از طرف کاربر) را می‌گیرد.
        if (await TryUpdateModelAsync(
                product,
                nameof(Product),
                p => p.Name, p => p.Category, p => p.Price, p => p.Stock, p => p.Description))
        {
            await _db.SaveChangesAsync();
            TempData["Toast"] = $"محصول «{product.Name}» با موفقیت ویرایش شد.";
            return RedirectToPage("Details", new { id });
        }

        // اعتبارسنجی ناموفق بود؛ همان فرم را با مقادیر واردشده و پیام‌های خطا نمایش می‌دهیم.
        Product.Id = id;
        return Page();
    }
}
