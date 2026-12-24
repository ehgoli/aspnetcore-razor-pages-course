# جلسه ۵: مدیریت فایل‌های Static در Razor Class Library

## 🎯 هدف این جلسه
- قرار دادن CSS و JavaScript در پوشه `wwwroot` کتابخانه
- فهمیدن مسیر `/_content/{نام-اسمبلی}/...`
- فعال کردن سرو فایل‌های استاتیک در پروژه میزبان

## 📚 ۱) فایل‌های Static کتابخانه
در پروژه RCL یک پوشه `wwwroot` می‌سازیم، دقیقاً مثل پروژه‌های وب:
```
TicketingSystem.Rcl/
└── wwwroot/
    ├── css/
    │   └── library.css     ← استایل‌های مشترک رابط کاربری (منتقل‌شده از فصل دوم)
    └── js/
        └── library.js      ← اسکریپت عمومی کتابخانه
```

### `library.css`
شامل استایل‌های مشترکی است که قبلاً در `wwwroot/css/site.css` پروژه فصل دوم بود (کارت‌ها، Badgeها، بخش مکالمات و ...) به‌علاوه استایل‌های مخصوص کتابخانه:
- `.rcl-hero` (بخش معرفی بالای صفحات کتابخانه)
- `.rcl-card` (کارت‌های کتابخانه)
- `.rcl-badge` (برچسب «RCL UI» در نوار بالا)
- `.faq-item` (آکاردئون پرسش‌های متداول)
- `html[data-rcl-ready="true"] [data-rcl-status]::after` (نمایش وضعیت بارگذاری JS کتابخانه)

### `library.js`
```javascript
(function () {
    "use strict";

    document.documentElement.setAttribute("data-rcl-ready", "true");
    console.info("TicketingSystem.Rcl → library.js با موفقیت بارگذاری شد.");
})();
```
این فایل یک علامت (`data-rcl-ready="true"`) روی تگ `<html>` می‌گذارد و پیامی در Console مرورگر چاپ می‌کند تا مطمئن شویم فایل استاتیک کتابخانه درست بارگذاری شده است.

## 📚 ۲) مسیر `_content` در مرورگر
فایل‌های استاتیک کتابخانه‌ها در Root پروژه میزبان قرار نمی‌گیرند؛ بلکه با پیشوند `_content/{نام اسمبلی}/` سرو می‌شوند:
```
/_content/TicketingSystem.Rcl/css/library.css
/_content/TicketingSystem.Rcl/js/library.js
```
نام `TicketingSystem.Rcl` همان **نام اسمبلی** کتابخانه است (نام فایل `.csproj`).

### تفاوت با فایل‌های استاتیک خود پروژه میزبان
| نوع | مسیر در مرورگر | محل فایل |
|---|---|---|
| فایل‌های پروژه میزبان | `/css/site.css` | `TicketingSystem.Web/wwwroot/css/site.css` |
| فایل‌های کتابخانه RCL | `/_content/TicketingSystem.Rcl/css/library.css` | `TicketingSystem.Rcl/wwwroot/css/library.css` |

در Layout مشترک (که خودش در RCL است) هر دو نوع لینک می‌شوند:
```cshtml
@* فایل Bootstrap از wwwroot پروژه میزبان *@
<link rel="stylesheet" href="~/lib/bootstrap/bootstrap.rtl.min.css" />

@* فایل‌های استاتیک کتابخانه RCL *@
<link rel="stylesheet" href="/_content/TicketingSystem.Rcl/css/library.css" />

@* فایل اختصاصی پروژه میزبان *@
<link rel="stylesheet" href="~/css/site.css" asp-append-version="true" />
...
<script src="/_content/TicketingSystem.Rcl/js/library.js"></script>
<script src="~/js/site.js" asp-append-version="true"></script>
```
> نکته: Bootstrap همچنان در اختیار پروژه میزبان است. کتابخانه به این فایل‌ها وابسته است اما آن‌ها را همراه خودش حمل نمی‌کند؛ فرض این است که پروژه میزبان Bootstrap و jQuery را در `wwwroot/lib` فراهم می‌کند (این وابستگی را در README کتابخانه مستند کنید).

## 📚 ۳) فعال‌سازی سرو فایل‌های استاتیک در میزبان
در `Program.cs` پروژه میزبان:
```csharp
app.UseHttpsRedirection();

// هم فایل‌های wwwroot پروژه میزبان و هم فایل‌های Static کتابخانه‌های RCL
// از مسیر /_content/{AssemblyName}/... سرو می‌شوند.
app.UseStaticFiles();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapRazorPages();
```
همان یک خط `app.UseStaticFiles()` کافی است؛ چون پروژه میزبان به RCL ارجاع دارد، ASP.NET Core فایل‌های Static کتابخانه را هم از مسیر `_content` ارائه می‌کند.

اگر از Minimal APIهای جدیدتر با `MapStaticAssets()` استفاده می‌کنید هم فایل‌های `_content` پشتیبانی می‌شوند؛ در این پروژه برای سادگی از `UseStaticFiles()` استفاده شده است.

## ⚠️ نکته: محیط اجرا (Development / Production)
- وقتی پروژه را با `dotnet run` (از پوشه پروژه) یا در محیط **Development** اجرا می‌کنید، فایل‌های Static کتابخانه‌ها از طریق فایل Manifest مربوط به Static Web Assets پیدا و سرو می‌شوند.
- اگر خروجی Build یا Publish را مستقیماً و بدون این Manifest اجرا کنید (مثلاً `dotnet TicketingSystem.Web.dll` در پوشه `bin` با محیط Production)، ممکن است فایل‌های `_content` پیدا نشوند.
- راه‌حل‌ها: اجرا با `dotnet run`، یا `dotnet publish` (که فایل‌های `_content` را کپی می‌کند)، یا اجرا با `ASPNETCORE_ENVIRONMENT=Development`.

## 🧪 قابل تست
| آدرس | نتیجه |
|---|---|
| `/_content/TicketingSystem.Rcl/css/library.css` | `200` با `Content-Type: text/css` |
| `/_content/TicketingSystem.Rcl/js/library.js` | `200` با `Content-Type: text/javascript` |
| `/css/site.css` | `200` (فایل میزبان) |
| `/lib/bootstrap/bootstrap.rtl.min.css` | `200` (Bootstrap میزبان) |

در مرورگر، در Console پیام `TicketingSystem.Rcl → library.js با موفقیت بارگذاری شد.` را می‌بینید و در Elements مقدار `data-rcl-ready="true"` روی `<html>` قرار دارد.

## 📂 فایل‌های این جلسه
- [TicketingSystem.Rcl/wwwroot/css/library.css](../../src/Chapter03.RclDemo/TicketingSystem.Rcl/wwwroot/css/library.css)
- [TicketingSystem.Rcl/wwwroot/js/library.js](../../src/Chapter03.RclDemo/TicketingSystem.Rcl/wwwroot/js/library.js)
- [TicketingSystem.Rcl/Pages/Shared/_Layout.cshtml](../../src/Chapter03.RclDemo/TicketingSystem.Rcl/Pages/Shared/_Layout.cshtml)
- [TicketingSystem.Web/Program.cs](../../src/Chapter03.RclDemo/TicketingSystem.Web/Program.cs)
- [TicketingSystem.Web/wwwroot/css/site.css](../../src/Chapter03.RclDemo/TicketingSystem.Web/wwwroot/css/site.css)

## ✅ خلاصه
- فایل‌های `wwwroot` کتابخانه در مسیر `/_content/{AssemblyName}/...` سرو می‌شوند.
- `UseStaticFiles()` در پروژه میزبان هم فایل‌های خود میزبان و هم فایل‌های `_content` کتابخانه‌ها را ارائه می‌کند.
- فایل‌های مشترک را در RCL و فایل‌های اختصاصی میزبان را در `wwwroot` خودش نگه دارید.
