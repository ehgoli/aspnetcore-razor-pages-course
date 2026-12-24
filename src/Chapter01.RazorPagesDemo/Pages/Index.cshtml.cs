using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RazorPagesDemo.Data;

namespace RazorPagesDemo.Pages;

// ============================================================================
// جلسه ۵: PageModel صفحه اصلی
// کد C# مربوط به هر صفحه در فایل کنار آن با پسوند .cshtml.cs قرار می‌گیرد.
// ============================================================================
public class IndexModel : PageModel
{
    private readonly AppDbContext _db;

    // جلسات ۱ و ۲۰: تزریق وابستگی (Dependency Injection) در سازنده PageModel
    public IndexModel(AppDbContext db)
    {
        _db = db;
    }

    public int ProductCount { get; private set; }
    public int RequestCount { get; private set; }

    // جلسه ۶: Handler پیش‌فرض برای درخواست‌های GET
    public async Task OnGetAsync()
    {
        ProductCount = await _db.Products.CountAsync();
        RequestCount = await _db.SupportRequests.CountAsync();
    }
}
