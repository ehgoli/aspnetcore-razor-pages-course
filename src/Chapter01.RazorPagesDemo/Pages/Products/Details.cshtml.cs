using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RazorPagesDemo.Data;
using RazorPagesDemo.Models;

namespace RazorPagesDemo.Pages.Products;

// ============================================================================
// جلسه ۸: مسیر سفارشی با پارامتر ورودی — @page "{id:int}" در فایل cshtml
//   آدرس: /Products/Details/5
//   مقدار {id:int} به‌عنوان پارامتر id به Handler پاس داده می‌شود.
// جلسه ۲۲: اگر محصولی با این شناسه نباشد، NotFound() برگردانده می‌شود (کد ۴۰۴).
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
            // جلسه ۲۲ و ۳۲: کد وضعیت 404 و نمایش صفحه سفارشی از طریق UseStatusCodePagesWithReExecute
            return NotFound();
        }

        return Page();
    }
}
