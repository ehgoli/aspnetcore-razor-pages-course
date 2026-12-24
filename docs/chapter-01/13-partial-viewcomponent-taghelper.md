# جلسه ۱۳: آشنایی با Partial View، View Component و Tag Helper

## 🎯 هدف این جلسه
- شکستن رابط کاربری به قطعات کوچک‌تر و قابل‌استفاده‌مجدد
- شناخت تفاوت Partial View، View Component و Tag Helper

## 📚 مقایسه کوتاه

| ابزار | چیست؟ | داده را از کجا می‌گیرد؟ | نمونه در پروژه |
|---|---|---|---|
| **Partial View** | قطعه‌ای از HTML که می‌توان در چند صفحه استفاده کرد | از صفحه والد (`model`) | `_ProductCard.cshtml` |
| **View Component** | مثل یک کامپوننت کوچک با منطق مستقل | خودش داده را از سرویس/دیتابیس می‌گیرد | `RecentProductsViewComponent` |
| **Tag Helper** | تگ یا Attribute سفارشی که HTML تولید می‌کند | از Attributeهای تگ | `<progress-bar>` و `asp-for` |

## 💻 ۱) Partial View
فایل `Pages/Shared/_ProductCard.cshtml` (نام فایل‌های Partial با `_` شروع می‌شود):
```cshtml
@model RazorPagesDemo.Models.Product
<div class="card h-100 shadow-sm">
    <div class="card-body">
        <h5>@Model.Name</h5>
        <p>@Model.Price.ToString("N0") ریال</p>
    </div>
</div>
```
استفاده در صفحه:
```cshtml
<partial name="_ProductCard" model="product" />
```

## 💻 ۲) View Component
فایل `ViewComponents/RecentProductsViewComponent.cs`:
```csharp
public class RecentProductsViewComponent : ViewComponent
{
    private readonly AppDbContext _db;
    public RecentProductsViewComponent(AppDbContext db) => _db = db;

    public async Task<IViewComponentResult> InvokeAsync(int count = 4)
    {
        var products = await _db.Products.AsNoTracking()
            .OrderByDescending(p => p.CreatedAt).Take(count).ToListAsync();
        return View(products);
    }
}
```
نمای آن در `Pages/Shared/Components/RecentProducts/Default.cshtml` است و در صفحه این‌گونه صدا زده می‌شود:
```cshtml
@await Component.InvokeAsync("RecentProducts", new { count = 4 })
```

## 💻 ۳) Tag Helper سفارشی
فایل `TagHelpers/ProgressBarTagHelper.cs`:
```csharp
[HtmlTargetElement("progress-bar")]
public class ProgressBarTagHelper : TagHelper
{
    public int Value { get; set; }
    public int Max { get; set; } = 100;
    public string Label { get; set; } = string.Empty;
    public string Color { get; set; } = "success";

    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.TagName = "div";
        // ... ساخت HTML نوار پیشرفت Bootstrap
    }
}
```
برای فعال شدن در صفحه، در `Pages/_ViewImports.cshtml` این خط اضافه شده است:
```cshtml
@addTagHelper *, RazorPagesDemo
```
و در صفحه:
```cshtml
<progress-bar value="72" max="100" label="پیشرفت دوره" color="success"></progress-bar>
```

## 📂 فایل‌های این جلسه
- [Pages/PartialsDemo.cshtml](../../src/Chapter01.RazorPagesDemo/Pages/PartialsDemo.cshtml)
- [Pages/PartialsDemo.cshtml.cs](../../src/Chapter01.RazorPagesDemo/Pages/PartialsDemo.cshtml.cs)
- [Pages/Shared/_ProductCard.cshtml](../../src/Chapter01.RazorPagesDemo/Pages/Shared/_ProductCard.cshtml)
- [ViewComponents/RecentProductsViewComponent.cs](../../src/Chapter01.RazorPagesDemo/ViewComponents/RecentProductsViewComponent.cs)
- [Pages/Shared/Components/RecentProducts/Default.cshtml](../../src/Chapter01.RazorPagesDemo/Pages/Shared/Components/RecentProducts/Default.cshtml)
- [TagHelpers/ProgressBarTagHelper.cs](../../src/Chapter01.RazorPagesDemo/TagHelpers/ProgressBarTagHelper.cs)

## ✅ خلاصه
- Partial View فقط HTML قابل‌استفاده مجدد است و داده را از والد می‌گیرد.
- View Component منطق و واکشی داده مستقل دارد و مناسب بخش‌هایی مثل «آخرین محصولات» است.
- Tag Helper سفارشی می‌تواند تگ‌های جدید HTML به Razor اضافه کند.
