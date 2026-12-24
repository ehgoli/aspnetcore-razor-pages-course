# جلسه ۸: ساخت مسیرهای سفارشی و پارامترهای ورودی صفحات

## 🎯 هدف این جلسه
- تعریف مسیر سفارشی برای یک صفحه با `@page`
- تعریف مسیر اضافه با Convention
- دریافت پارامتر از مسیر (Route Parameter)

## 📚 مسیر سفارشی با `@page`

می‌توانید بعد از `@page` قالب آدرس را خودتان تعیین کنید:

```cshtml
@* فایل: Pages/Products/Details.cshtml *@
@page "{id:int}"
@model RazorPagesDemo.Pages.Products.DetailsModel
```

نتیجه: این صفحه دیگر `/Products/Details` نیست، بلکه فقط با آدرسی مثل `/Products/Details/5` باز می‌شود.

نکته: `:int` یک **Route Constraint** است؛ یعنی اگر به‌جای عدد متن باشد (مثلاً `/Products/Details/abc`) مسیر Match نمی‌شود و ۴۰۴ برمی‌گردد.

## 💻 دریافت پارامتر در PageModel
```csharp
public class DetailsModel : PageModel
{
    public Product? Product { get; private set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        Product = await _db.Products.FirstOrDefaultAsync(p => p.Id == id);
        if (Product is null)
        {
            return NotFound();
        }
        return Page();
    }
}
```
نام پارامتر متد (`id`) با نام داخل `{id:int}` یکی است؛ Model Binding مقدار را از URL پر می‌کند.

## ➕ مسیر اضافه با Convention
می‌توان یک صفحه را از چند آدرس در دسترس قرار داد:

```csharp
builder.Services.AddRazorPages(options =>
{
    // صفحه About هم با /About و هم با /about-us باز می‌شود
    options.Conventions.AddPageRoute("/About", "about-us");
});
```

## 🔍 پارامترهای Query String
پارامترهایی که با `?` می‌آیند (مثل `/Products?Category=کتاب`) با `[BindProperty(SupportsGet = true)]` یا پارامتر متد Handler دریافت می‌شوند:

```csharp
[BindProperty(SupportsGet = true)]
public string? Category { get; set; }
```

## 📂 فایل‌های این جلسه
- [Pages/Products/Details.cshtml](../../src/Chapter01.RazorPagesDemo/Pages/Products/Details.cshtml)
- [Pages/Products/Details.cshtml.cs](../../src/Chapter01.RazorPagesDemo/Pages/Products/Details.cshtml.cs)
- [Program.cs](../../src/Chapter01.RazorPagesDemo/Program.cs)
- [Pages/About.cshtml](../../src/Chapter01.RazorPagesDemo/Pages/About.cshtml)

## ✅ خلاصه
- `@page "{id:int}"` مسیر سفارشی همراه با محدودیت نوع می‌سازد.
- پارامترهای مسیر در متد Handler (مثل `OnGetAsync(int id)`) دریافت می‌شوند.
- `AddPageRoute` به یک صفحه مسیر اضافه می‌دهد.
