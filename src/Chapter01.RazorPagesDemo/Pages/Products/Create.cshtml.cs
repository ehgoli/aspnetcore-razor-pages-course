using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorPagesDemo.Data;
using RazorPagesDemo.Models;

namespace RazorPagesDemo.Pages.Products;

// ============================================================================
// جلسه ۲۴: افزودن محصول جدید (Create)
//   - OnGet: نمایش فرم خالی
//   - OnPost: دریافت داده‌های فرم (Model Binding) → اعتبارسنجی (ModelState) → ذخیره در دیتابیس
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
        // جلسه ۱۷: اعتبارسنجی خودکار بر اساس DataAnnotations
        if (!ModelState.IsValid)
        {
            return Page();
        }

        Product.CreatedAt = DateTime.Now;
        _db.Products.Add(Product);
        await _db.SaveChangesAsync();

        // جلسه ۱۲: پیام موفقیت با TempData (بعد از Redirect خوانده می‌شود)
        TempData["Toast"] = $"محصول «{Product.Name}» با موفقیت اضافه شد.";

        // الگوی PRG: بعد از POST موفق، Redirect به صفحه جزئیات همان محصول
        return RedirectToPage("Details", new { id = Product.Id });
    }
}
