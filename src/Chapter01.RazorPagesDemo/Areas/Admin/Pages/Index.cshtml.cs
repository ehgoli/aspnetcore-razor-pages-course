using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RazorPagesDemo.Data;

namespace RazorPagesDemo.Areas.Admin.Pages;

// ============================================================================
// جلسه ۱۵: صفحات Area — ساختار پوشه: Areas/Admin/Pages
//   آدرس این صفحه: /Admin  یا  /Admin/Index
// جلسه ۳۱: با Attribute [Authorize(Roles = "Admin")] فقط مدیران به این صفحه دسترسی دارند.
//   کاربر عادی (نقش User) به صفحه AccessDenied با کد ۴۰۳ هدایت می‌شود.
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
