# جلسه ۲۴: افزودن و ویرایش اطلاعات

## 🎯 هدف این جلسه
- پیاده‌سازی Create (افزودن محصول جدید)
- پیاده‌سازی Edit (ویرایش محصول با جلوگیری از Overposting)

## 💻 الف) افزودن محصول: `Pages/Products/Create.cshtml.cs`
```csharp
public class CreateModel : PageModel
{
    private readonly AppDbContext _db;
    public CreateModel(AppDbContext db) => _db = db;

    [BindProperty]
    public Product Product { get; set; } = new();

    public void OnGet() { }   // نمایش فرم خالی

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();    // نمایش دوباره فرم با خطاها
        }

        Product.CreatedAt = DateTime.Now;   // مقدار سمت سرور (نه از فرم)
        _db.Products.Add(Product);
        await _db.SaveChangesAsync();

        TempData["Toast"] = $"محصول «{Product.Name}» با موفقیت اضافه شد.";
        return RedirectToPage("Details", new { id = Product.Id });   // PRG
    }
}
```
نکات:
- فیلدهای تاریخ و شناسه در سرور مقداردهی می‌شوند.
- بعد از POST موفق، کاربر به صفحه جزئیات می‌رود (الگوی Post-Redirect-Get) تا با رفرش صفحه، محصول دوباره ثبت نشود.

## 💻 ب) ویرایش محصول: `Pages/Products/Edit.cshtml.cs`
```csharp
public class EditModel : PageModel
{
    private readonly AppDbContext _db;
    public EditModel(AppDbContext db) => _db = db;

    [BindProperty]
    public Product Product { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product is null) return NotFound();

        Product = product;   // پر کردن فرم با مقادیر فعلی
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product is null) return NotFound();

        // فقط همین فیلدها از فرم خوانده و به‌روزرسانی می‌شوند (جلوگیری از Overposting)
        if (await TryUpdateModelAsync(
                product,
                nameof(Product),
                p => p.Name, p => p.Category, p => p.Price, p => p.Stock, p => p.Description))
        {
            await _db.SaveChangesAsync();
            TempData["Toast"] = $"محصول «{product.Name}» با موفقیت ویرایش شد.";
            return RedirectToPage("Details", new { id });
        }

        // اعتبارسنجی ناموفق: شناسه را برای لینک‌ها و رندر دوباره ست می‌کنیم
        Product.Id = id;
        return Page();
    }
}
```

### چرا `TryUpdateModelAsync`؟
اگر مستقیم `[BindProperty] public Product Product` را روی موجودیت Tracked شده بایند کنیم، کاربر می‌تواند با دستکاری فرم فیلدهایی مثل `CreatedAt` یا `Id` را هم تغییر دهد (Overposting). با `TryUpdateModelAsync` و لیست سفید فیلدها، فقط فیلدهای مجاز به‌روزرسانی می‌شوند و اعتبارسنجی هم انجام می‌شود.

## 💻 Viewها
- `Create.cshtml` و `Edit.cshtml` هر دو فرم‌هایی با `asp-for` و `asp-validation-for` و `asp-validation-summary` دارند.
- در انتهای هر دو، Partial اسکریپت‌های Validation قرار گرفته تا اعتبارسنجی سمت کاربر فعال شود:
```cshtml
@section Scripts {
    <partial name="_ValidationScriptsPartial" />
}
```
- فرم Edit به آدرس فعلی (`/Products/Edit/5`) پست می‌شود و `id` از مسیر خوانده می‌شود.

## 📂 فایل‌های این جلسه
- [Pages/Products/Create.cshtml](../../src/Chapter01.RazorPagesDemo/Pages/Products/Create.cshtml)
- [Pages/Products/Create.cshtml.cs](../../src/Chapter01.RazorPagesDemo/Pages/Products/Create.cshtml.cs)
- [Pages/Products/Edit.cshtml](../../src/Chapter01.RazorPagesDemo/Pages/Products/Edit.cshtml)
- [Pages/Products/Edit.cshtml.cs](../../src/Chapter01.RazorPagesDemo/Pages/Products/Edit.cshtml.cs)
- [Models/Product.cs](../../src/Chapter01.RazorPagesDemo/Models/Product.cs)

## ✅ خلاصه
- Create: بررسی ModelState → مقداردهی فیلدهای سرور → ذخیره → Redirect (PRG).
- Edit: دریافت رکورد، به‌روزرسانی امن با `TryUpdateModelAsync` و لیست سفید فیلدها.
- در صورت خطای اعتبارسنجی، همان صفحه با `return Page()` و پیام‌های خطا نمایش داده می‌شود.
