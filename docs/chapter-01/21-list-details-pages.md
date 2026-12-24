# جلسه ۲۱: پیاده‌سازی صفحات نمایش فهرست و جزئیات

## 🎯 هدف این جلسه
- نمایش فهرست محصولات از دیتابیس (Read)
- نمایش صفحه جزئیات یک محصول با پارامتر مسیر `{id}`

## 💻 ۱) فهرست محصولات: `Pages/Products/Index.cshtml.cs`
```csharp
public class IndexModel : PageModel
{
    private readonly AppDbContext _db;
    public IndexModel(AppDbContext db) => _db = db;

    public List<Product> Products { get; private set; } = [];

    public async Task OnGetAsync()
    {
        Products = await _db.Products
            .AsNoTracking()                        // نیازی به Track تغییرات نداریم → سریع‌تر
            .OrderByDescending(p => p.CreatedAt)   // جدیدترین‌ها اول
            .ToListAsync();
    }
}
```

نکات EF Core:
- `AsNoTracking()` برای Queryهای فقط‌خواندنی بهینه‌تر است.
- `ToListAsync()` Query را به‌صورت Async اجرا می‌کند.

در View (`Pages/Products/Index.cshtml`) محصولات در جدول/کارت نمایش داده می‌شوند و برای هر محصول لینک‌های مشاهده، ویرایش و حذف قرار دارد:
```cshtml
<a asp-page="Details" asp-route-id="@product.Id">جزئیات</a>
<a asp-page="Edit" asp-route-id="@product.Id">ویرایش</a>
<a asp-page="Delete" asp-route-id="@product.Id">حذف</a>
```

## 💻 ۲) صفحه جزئیات: `Pages/Products/Details.cshtml`
```cshtml
@page "{id:int}"
@model RazorPagesDemo.Pages.Products.DetailsModel
```
- مسیر سفارشی `{id:int}` باعث می‌شود آدرس به‌صورت `/Products/Details/5` باشد.
- اگر `id` عدد نباشد، مسیر Match نمی‌شود و ۴۰۴ برمی‌گردد.

`Pages/Products/Details.cshtml.cs`:
```csharp
public async Task<IActionResult> OnGetAsync(int id)
{
    Product = await _db.Products
        .AsNoTracking()
        .FirstOrDefaultAsync(p => p.Id == id);

    if (Product is null)
    {
        return NotFound();   // محصول وجود ندارد → ۴۰۴ (صفحه سفارشی جلسه ۳۲)
    }

    return Page();
}
```

## 💻 بازگشت به فهرست
```cshtml
<a asp-page="Index">→ بازگشت به فهرست</a>
```

## 📂 فایل‌های این جلسه
- [Pages/Products/Index.cshtml](../../src/Chapter01.RazorPagesDemo/Pages/Products/Index.cshtml)
- [Pages/Products/Index.cshtml.cs](../../src/Chapter01.RazorPagesDemo/Pages/Products/Index.cshtml.cs)
- [Pages/Products/Details.cshtml](../../src/Chapter01.RazorPagesDemo/Pages/Products/Details.cshtml)
- [Pages/Products/Details.cshtml.cs](../../src/Chapter01.RazorPagesDemo/Pages/Products/Details.cshtml.cs)

## ✅ خلاصه
- فهرست محصولات با `ToListAsync` و `AsNoTracking` از SQLite خوانده می‌شود.
- صفحه جزئیات با `@page "{id:int}"` و پارامتر `id` کار می‌کند.
- اگر رکورد پیدا نشود `NotFound()` برمی‌گردانیم.
