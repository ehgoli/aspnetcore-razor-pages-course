# جلسه ۴: ارائه و استفاده از Razor Pageها از طریق کتابخانه

## 🎯 هدف این جلسه
- ساخت صفحات کامل Razor Pages داخل کتابخانه RCL
- دسترسی خودکار پروژه میزبان به این صفحات
- افزودن مسیر سفارشی برای صفحه کتابخانه با `AddPageRoute`

## 📚 ۱) صفحات کتابخانه
کتابخانه دو صفحه در پوشه `Pages/Help` دارد:

| فایل | مسیر پیش‌فرض | توضیح |
|---|---|---|
| `Pages/Help/Index.cshtml(.cs)` | `/Help` و `/Help/Index` | صفحه راهنمای کتابخانه |
| `Pages/Help/Faq.cshtml(.cs)` | `/Help/Faq` (و مسیر اضافه `/faq`) | پرسش‌های متداول |

این صفحات namespace مخصوص خودشان را دارند: `TicketingSystem.Rcl.Pages.Help`.
(چون در `_ViewImports` کتابخانه `@namespace TicketingSystem.Rcl.Pages` تعریف شده است.)

## 📚 ۲) نمونه صفحه کامل در RCL: `Help/Faq`
`Pages/Help/Faq.cshtml.cs`:
```csharp
namespace TicketingSystem.Rcl.Pages.Help;

public class FaqModel : PageModel
{
    public record FaqItem(string Question, string Answer);

    public List<FaqItem> Items { get; } =
    [
        new("چطور یک تیکت جدید ثبت کنم؟",
            "پس از ورود به سامانه، از منوی «ثبت تیکت جدید» استفاده کنید..."),
        new("چرا تیکت‌های دیگران را نمی‌بینم؟",
            "کاربران عادی فقط تیکت‌های خودشان را می‌بینند..."),
        // ...
    ];

    public void OnGet() { }
}
```
`Pages/Help/Faq.cshtml`:
```cshtml
@page
@model TicketingSystem.Rcl.Pages.Help.FaqModel
@{
    ViewData["Title"] = "پرسش‌های متداول";
}

<div class="d-flex flex-wrap justify-content-between align-items-center gap-2 mb-3">
    <div>
        <h1 class="h3 mb-1">❓ پرسش‌های متداول</h1>
        <p class="text-muted small mb-0">
            این صفحه از کتابخانه <code>TicketingSystem.Rcl</code> می‌آید و از دو مسیر قابل دسترسی است:
            <code>/Help/Faq</code> و <code>/faq</code>
        </p>
    </div>
    <a class="btn btn-outline-primary btn-sm" asp-page="/Help/Index">راهنمای کتابخانه</a>
</div>

<div class="accordion" id="faqAccordion">
    @foreach (var item in Model.Items.Select((value, index) => (value, index)))
    {
        var collapseId = $"faqCollapse{item.index}";
        <div class="accordion-item faq-item">
            <h2 class="accordion-header">
                <button class="accordion-button @(item.index == 0 ? "" : "collapsed")" type="button"
                        data-bs-toggle="collapse" data-bs-target="#@collapseId">
                    @item.value.Question
                </button>
            </h2>
            <div id="@collapseId" class="accordion-collapse collapse @(item.index == 0 ? "show" : "")"
                 data-bs-parent="#faqAccordion">
                <div class="accordion-body">@item.value.Answer</div>
            </div>
        </div>
    }
</div>
```

## 📚 ۳) استفاده از DI در صفحه کتابخانه
صفحه `Help/Index` از سرویس `LibraryInfo` استفاده می‌کند که در `AddTicketingSharedUi` ثبت شده است:
```csharp
public class IndexModel : PageModel
{
    private readonly LibraryInfo _library;
    public IndexModel(LibraryInfo library) => _library = library;

    public LibraryInfo Library => _library;
    public void OnGet() { }
}
```
در View:
```cshtml
<p><strong>نام:</strong> <code>@Model.Library.Name</code></p>
<p><strong>نسخه:</strong> @Model.Library.Version</p>
```
این صفحه نشان می‌دهد که صفحات کتابخانه هم مثل صفحات معمولی از DI، `ViewData`، Layout و Partialها استفاده می‌کنند.

## 📚 ۴) آیا باید کاری برای دسترسی به صفحات RCL انجام دهیم؟
خیر! وقتی پروژه میزبان به کتابخانه `ProjectReference` داشته باشد و `app.MapRazorPages()` اجرا شود، صفحات کتابخانه **به‌صورت خودکار** در مسیرهایشان در دسترس هستند:
- `/Help` → `TicketingSystem.Rcl/Pages/Help/Index.cshtml`
- `/Help/Faq` → `TicketingSystem.Rcl/Pages/Help/Faq.cshtml`

نکته مهم: اگر پروژه میزبان خودش صفحه‌ای با همان مسیر داشته باشد، نسخه میزبان اولویت دارد (این را در جلسه ۶ کامل بررسی می‌کنیم).

## 📚 ۵) مسیر سفارشی برای صفحه کتابخانه
در Extension Method کتابخانه می‌توانیم برای صفحات RCL مسیر اضافه ثبت کنیم:
```csharp
services.Configure<RazorPagesOptions>(options =>
{
    // صفحه /Help/Faq هم از آدرس کوتاه /faq در دسترس است
    options.Conventions.AddPageRoute("/Help/Faq", "faq");
});
```
نتیجه:
- `/Help/Faq` → صفحه پرسش‌های متداول (مسیر پیش‌فرض)
- `/faq` → همان صفحه (مسیر سفارشی)

### ⚠️ خطای AmbiguousMatch
مسیرهای Razor Pages به بزرگی و کوچکی حروف **حساس نیستند**. پس اگر مسیر سفارشی `help/faq` را ثبت کنیم، این مسیر با مسیر پیش‌فرض `/Help/Faq` یکسان می‌شود و هنگام درخواست `/Help/Faq` خطای زیر رخ می‌دهد:
```
Microsoft.AspNetCore.Routing.Matching.AmbiguousMatchException:
The request matched multiple endpoints. Matches: /Help/Faq, /Help/Faq
```
به همین دلیل مسیر کوتاه `/faq` انتخاب شده است که با هیچ مسیر پیش‌فرضی تداخل ندارد.

## 🧪 قابل تست
| آدرس | نتیجه |
|---|---|
| `/Help` | صفحه راهنمای RCL (مگر اینکه میزبان Override کرده باشد) |
| `/Help/Index` | همان صفحه راهنما |
| `/Help/Faq` | صفحه پرسش‌های متداول از کتابخانه |
| `/faq` | همان صفحه با مسیر سفارشی |
| `/FAQ` | همان صفحه (حساس نبودن به بزرگی/کوچکی حروف) |

## 📂 فایل‌های این جلسه
- [TicketingSystem.Rcl/Pages/Help/Index.cshtml](../../src/Chapter03.RclDemo/TicketingSystem.Rcl/Pages/Help/Index.cshtml)
- [TicketingSystem.Rcl/Pages/Help/Index.cshtml.cs](../../src/Chapter03.RclDemo/TicketingSystem.Rcl/Pages/Help/Index.cshtml.cs)
- [TicketingSystem.Rcl/Pages/Help/Faq.cshtml](../../src/Chapter03.RclDemo/TicketingSystem.Rcl/Pages/Help/Faq.cshtml)
- [TicketingSystem.Rcl/Pages/Help/Faq.cshtml.cs](../../src/Chapter03.RclDemo/TicketingSystem.Rcl/Pages/Help/Faq.cshtml.cs)
- [TicketingSystemRclExtensions.cs](../../src/Chapter03.RclDemo/TicketingSystem.Rcl/TicketingSystemRclExtensions.cs)

## ✅ خلاصه
- صفحات کامل Razor Pages (`.cshtml` + `.cshtml.cs`) را می‌توان داخل RCL قرار داد.
- صفحات RCL بدون تنظیم اضافه در پروژه میزبان در دسترس هستند و namespace مخصوص خودشان را دارند.
- هر صفحه RCL می‌تواند از DI، Layout و Partialها استفاده کند.
- با `AddPageRoute` می‌توان به صفحات کتابخانه مسیر اضافه داد؛ مراقب تداخل مسیرها (حساس نبودن به حروف بزرگ/کوچک) باشید.
