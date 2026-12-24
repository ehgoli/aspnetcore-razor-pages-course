# جلسه ۲۵: پیاده‌سازی فرایند حذف

## 🎯 هدف این جلسه
- حذف محصول با الگوی دو مرحله‌ای (تأیید → حذف)
- رعایت اصول امنیتی (حذف فقط با POST)

## 📚 چرا دو مرحله‌ای؟
- **GET** برای نمایش صفحه تأیید: در این مرحله هیچ چیزی حذف نمی‌شود و کاربر می‌بیند چه چیزی حذف خواهد شد.
- **POST** برای حذف واقعی: فقط وقتی کاربر دکمه «بله، حذف کن» را می‌زند.

چرا حذف با GET ممنوع است؟ چون لینک‌های GET می‌توانند توسط مرورگر، موتور جست‌وجو یا یک سایت مخرب (CSRF با `<img src="...">`) به‌صورت ناخواسته اجرا شوند و داده‌ها را پاک کنند.

## 💻 PageModel: `Pages/Products/Delete.cshtml.cs`
```csharp
public class DeleteModel : PageModel
{
    private readonly AppDbContext _db;
    public DeleteModel(AppDbContext db) => _db = db;

    public Product? Product { get; private set; }

    // مرحله ۱: نمایش صفحه تأیید (بدون حذف)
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

    // مرحله ۲: حذف واقعی بعد از تأیید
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
        return RedirectToPage("Index");   // PRG
    }
}
```

## 💻 View: `Pages/Products/Delete.cshtml`
- اطلاعات محصول (نام، دسته‌بندی، قیمت) را نمایش می‌دهد تا کاربر بداند چه چیزی را حذف می‌کند.
- فرم حذف:
```cshtml
<form method="post" class="d-flex gap-2">
    <button type="submit" class="btn btn-danger">بله، حذف کن</button>
    <a class="btn btn-outline-secondary" asp-page="Details" asp-route-id="@Model.Product.Id">انصراف</a>
</form>
```
- در صفحه جزئیات جلسه ۲۱، لینک «حذف» به `/Products/Delete/{id}` (درخواست GET) می‌رود.

## 📚 نقش صفحه مسیر
مسیر صفحه `@page "{id:int}"` است؛ پس آدرس‌ها به شکل `/Products/Delete/5` هستند و `id` در هر دو Handler (`OnGetAsync` و `OnPostAsync`) از مسیر خوانده می‌شود.

## 📚 Middleware خطاها
اگر محصول در POST وجود نداشته باشد (مثلاً قبلاً حذف شده)، `NotFound()` برمی‌گردد و صفحه سفارشی ۴۰۴ نمایش داده می‌شود. اگر درخواست POST بدون توکن Anti-forgery باشد، پاسخ ۴۰۰ است.

## 📂 فایل‌های این جلسه
- [Pages/Products/Delete.cshtml](../../src/Chapter01.RazorPagesDemo/Pages/Products/Delete.cshtml)
- [Pages/Products/Delete.cshtml.cs](../../src/Chapter01.RazorPagesDemo/Pages/Products/Delete.cshtml.cs)
- [Pages/Products/Details.cshtml](../../src/Chapter01.RazorPagesDemo/Pages/Products/Details.cshtml)

## ✅ خلاصه
- حذف همیشه باید با POST و همراه توکن Anti-forgery باشد.
- صفحه تأیید (GET) و عملیات حذف (POST) را جدا کنید.
- بعد از حذف موفق با `RedirectToPage("Index")` به فهرست برگردید و پیام را با TempData نشان دهید.
