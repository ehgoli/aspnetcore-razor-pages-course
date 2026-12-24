using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RazorPagesDemo.Data;

namespace RazorPagesDemo.ViewComponents;

// ============================================================================
// جلسه ۱۳: View Component برای نمایش جدیدترین محصولات
// تفاوت با Partial View:
//   - Partial View فقط یک قطعه HTML است و داده را از صفحه می‌گیرد.
//   - View Component خودش منطق و واکشی داده را دارد و می‌تواند وابستگی (DI) بگیرد.
// نمای پیش‌فرض این View Component در مسیر زیر قرار دارد:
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

        // مقدار پیش‌فرض View() یعنی نمای Default.cshtml در پوشه Components/RecentProducts
        return View(products);
    }
}
