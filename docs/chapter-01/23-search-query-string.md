# جلسه ۲۳: پیاده‌سازی جست‌وجو با Query String و Model Binding

## 🎯 هدف این جلسه
- جست‌وجو در محصولات با پارامترهای GET
- فیلتر بر اساس دسته‌بندی و نگه‌داشتن مقادیر در فرم

## 📚 چرا Query String؟
در فرم جست‌وجو از متد `GET` استفاده می‌کنیم:
```
/Products?Search=کتاب&Category=کتاب
```
مزایا:
- آدرس قابل اشتراک‌گذاری و قابل نشانه‌گذاری (Bookmark) است.
- رفرش صفحه مشکلی ایجاد نمی‌کند.
- با دکمه Back مرورگر سازگار است.

## 💻 PageModel: `Pages/Products/Index.cshtml.cs`
```csharp
[BindProperty(SupportsGet = true)]
[Display(Name = "جست‌وجو")]
public string? Search { get; set; }

[BindProperty(SupportsGet = true)]
[Display(Name = "دسته‌بندی")]
public string? Category { get; set; }

public List<string> Categories { get; private set; } = [];
public List<Product> Products { get; private set; } = [];

public async Task OnGetAsync()
{
    Categories = await _db.Products
        .Select(p => p.Category).Distinct().OrderBy(c => c).ToListAsync();

    var query = _db.Products.AsNoTracking().AsQueryable();

    if (!string.IsNullOrWhiteSpace(Search))
    {
        var term = Search.Trim();
        query = query.Where(p =>
            p.Name.Contains(term) ||
            (p.Description != null && p.Description.Contains(term)));
    }

    if (!string.IsNullOrWhiteSpace(Category))
    {
        query = query.Where(p => p.Category == Category);
    }

    Products = await query
        .OrderByDescending(p => p.CreatedAt)
        .ToListAsync();
}
```

نکات:
- `SupportsGet = true` باعث می‌شود مقدار از Query String هم خوانده شود.
- شرط‌ها را کم‌کم به `IQueryable` اضافه می‌کنیم تا همه در یک Query SQL به دیتابیس ارسال شوند.
- `Contains` در EF Core به `LIKE '%term%'` ترجمه می‌شود.

## 💻 View: فرم جست‌وجو (`Pages/Products/Index.cshtml`)
```cshtml
<form method="get" class="row g-2 align-items-end">
    <div class="col-md-5">
        <label asp-for="Search" class="form-label small"></label>
        <input asp-for="Search" class="form-control" placeholder="نام یا توضیحات محصول..." />
    </div>
    <div class="col-md-4">
        <label asp-for="Category" class="form-label small"></label>
        <select asp-for="Category" class="form-select">
            <option value="">همه دسته‌بندی‌ها</option>
            @foreach (var category in Model.Categories)
            {
                <option value="@category">@category</option>
            }
        </select>
    </div>
    <div class="col-md-3 d-flex gap-2">
        <button type="submit" class="btn btn-primary flex-grow-1">جست‌وجو</button>
        <a class="btn btn-outline-secondary" asp-page="Index">پاک کردن</a>
    </div>
</form>
```
- Tag Helperهای `asp-for` مقدار فعلی فیلتر را در فرم نگه می‌دارند (بعد از جست‌وجو، متن جست‌وجو پاک نمی‌شود).
- لینک «پاک کردن» به `/Products` (بدون Query String) می‌رود.

## 💻 نمایش نتیجه
```cshtml
<p class="text-muted">تعداد نمایش‌داده‌شده: @Model.Products.Count محصول</p>
```
اگر نتیجه‌ای نباشد، پیام مناسب با لینک حذف فیلترها نمایش داده می‌شود.

## 📂 فایل‌های این جلسه
- [Pages/Products/Index.cshtml](../../src/Chapter01.RazorPagesDemo/Pages/Products/Index.cshtml)
- [Pages/Products/Index.cshtml.cs](../../src/Chapter01.RazorPagesDemo/Pages/Products/Index.cshtml.cs)

## ✅ خلاصه
- فرم جست‌وجو باید `method="get"` باشد تا فیلترها در Query String بیایند.
- با `[BindProperty(SupportsGet = true)]` مقادیر Query String را دریافت کنید.
- شرط‌ها را روی `IQueryable` بسازید تا در دیتابیس اجرا شوند.
