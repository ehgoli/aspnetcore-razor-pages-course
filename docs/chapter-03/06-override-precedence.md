# جلسه ۶: اولویت‌بندی و سفارشی‌سازی فایل‌ها و صفحات کتابخانه

## 🎯 هدف این جلسه
- فهمیدن اینکه وقتی فایلی در کتابخانه و پروژه میزبان هم‌نام باشد، کدام برنده است
- بازنویسی (Override) یک صفحه کتابخانه در پروژه میزبان
- محدودیت‌های Override فایل‌های Static و راه‌حل‌ها

## 📚 ۱) قانون کلی اولویت
Razor در جست‌وجوی فایل‌ها (صفحات، Partialها، Layoutها) ابتدا **پروژه میزبان** را نگاه می‌کند و اگر پیدا نکرد، سراغ کتابخانه‌های RCL ارجاع‌شده می‌رود:

```
اولویت ۱: فایل‌های پروژه میزبان (TicketingSystem.Web)
اولویت ۲: فایل‌های کتابخانه‌های RCL (TicketingSystem.Rcl)
```
این همان چیزی است که «سفارشی‌سازی با Override» را ممکن می‌کند.

## 📚 ۲) نمونه عملی: Override صفحه `/Help/Index`
کتابخانه `TicketingSystem.Rcl` صفحه `Pages/Help/Index.cshtml(.cs)` را با namespace `TicketingSystem.Rcl.Pages.Help` دارد.

پروژه میزبان هم فایل‌های هم‌نامی در `TicketingSystem.Web/Pages/Help/` ساخته است:
- `Pages/Help/Index.cshtml` با `@model TicketingSystem.Pages.Help.IndexModel`
- `Pages/Help/Index.cshtml.cs` (namespace `TicketingSystem.Pages.Help`)

نتیجه در زمان اجرا:
- `/Help` و `/Help/Index` → **نسخه پروژه میزبان** نمایش داده می‌شود (متن «این صفحه نسخه پروژه میزبان»)، نه نسخه کتابخانه.
- صفحه `Help/Faq` در کتابخانه Override نشده → نسخه کتابخانه نمایش داده می‌شود.

### نکته مهم: چطور Override کنیم؟
1. در پروژه میزبان، در همان مسیر نسبی (مثلاً `Pages/Help/Index.cshtml`) فایل بسازید.
2. `@page` را بدون تغییر مسیر بگذارید.
3. `@model` باید به مدل پروژه میزبان اشاره کند (در namespace پروژه میزبان، مثلاً `TicketingSystem.Pages.Help.IndexModel`).
4. اگر می‌خواهید فقط ظاهر را عوض کنید، فایل `.cshtml.cs` کتابخانه استفاده نمی‌شود و مدل خودتان را می‌نویسید.

اگر فایل‌های پروژه میزبان را حذف کنید و دوباره Build و اجرا کنید، همان مسیر `/Help` به نسخه کتابخانه برمی‌گردد (نسخه RCL: «راهنمای سامانه تیکت» با برچسب «صفحه از کتابخانه TicketingSystem.Rcl»).

## 📚 ۳) Override در سطح Layout
اگر پروژه میزبان فایل `Pages/Shared/_Layout.cshtml` داشته باشد، آن هم نسخه کتابخانه را جایگزین می‌کند. در پروژه `TicketingSystem.Web` این فایل عمداً **وجود ندارد** تا Layout کتابخانه استفاده شود؛ `Pages/_ViewStart.cshtml` میزبان به `/Pages/Shared/_Layout.cshtml` اشاره می‌کند که در RCL پیدا می‌شود.

اگر می‌خواهید Layout را سفارشی کنید:
- یا کل Layout را در میزبان کپی و ویرایش کنید (Override کامل)،
- یا Layout خودتان را در میزبان بسازید که مثلاً از Partialهای RCL استفاده می‌کند.

## 📚 ۴) Override Partialها
Partialها هم با نام جست‌وجو می‌شوند. اگر پروژه میزبان فایل `Pages/Shared/_Toast.cshtml` بسازد، `<partial name="_Toast" ... />` نسخه میزبان را نمایش می‌دهد؛ در غیر این صورت نسخه RCL استفاده می‌شود.
- در این پروژه `_Toast` و `_ValidationScriptsPartial` فقط در RCL هستند و میزبان آن‌ها را Override نکرده است.
- در عوض `_StatusBadge` و `_PriorityBadge` فقط در میزبان هستند (چون به Enumهای میزبان وابسته‌اند).

## 📚 ۵) Override فایل‌های Static: محدودیت مهم
فایل‌های Static کتابخانه در مسیر `/_content/TicketingSystem.Rcl/...` سرو می‌شوند. اگر بخواهید فایلی با **همان مسیر** در پروژه میزبان بگذارید:
```
TicketingSystem.Web/wwwroot/_content/TicketingSystem.Rcl/css/library.css
```
هنگام Build خطای تداخل رخ می‌دهد:
```
error : Conflicting assets with the same target path
'_content/TicketingSystem.Rcl/css/library.css'.
For assets '.../TicketingSystem.Rcl/wwwroot/css/library.css' and
'.../TicketingSystem.Web/wwwroot/_content/TicketingSystem.Rcl/css/library.css'
```
یعنی نمی‌توانید مستقیماً فایل Static کتابخانه را با همان مسیر `_content` بازنویسی کنید.

### راه‌حل‌های پیشنهادی
1. **فایل CSS/JS سفارشی خودتان را در مسیر دیگری بگذارید و بعد از فایل کتابخانه لینک کنید:**
```cshtml
<link rel="stylesheet" href="/_content/TicketingSystem.Rcl/css/library.css" />
<link rel="stylesheet" href="~/css/site.css" asp-append-version="true" />
```
چون `site.css` بعد از `library.css` بارگذاری می‌شود، قوانین CSS آن (مثل `.host-note` یا بازنویسی یک کلاس) برنده می‌شوند. در پروژه ما `site.css` دقیقاً همین نقش را دارد.
2. **رابط‌های قابل‌تنظیم (CSS Variables):** کتابخانه می‌تواند رنگ‌ها و اندازه‌ها را با متغیرهای CSS تعریف کند تا میزبان فقط متغیرها را در `:root` عوض کند.
3. **Override کامل Layout یا Partial:** به‌جای دستکاری فایل Static، Layout را در میزبان بازنویسی کنید و لینک فایل موردنظرتان را قرار دهید.
4. **فایل‌های قابل‌پیکربندی:** کتابخانه می‌تواند گزینه‌هایی از طریق Extension Method بگیرد تا رفتار یا ظاهر پیش‌فرض تغییر کند.

## 🧪 قابل تست
| آزمایش | نتیجه |
|---|---|
| `/Help` با فایل‌های `Pages/Help/Index.*` در میزبان | نمایش نسخه میزبان + Layout کتابخانه (`RCL UI`) |
| حذف موقت فایل‌های `Pages/Help/Index.*` میزبان و Build | `/Help` نسخه کتابخانه را نشان می‌دهد |
| ایجاد `wwwroot/_content/TicketingSystem.Rcl/css/library.css` در میزبان | خطای Build: Conflicting assets |
| `/Help/Faq` و `/faq` | همیشه نسخه کتابخانه (در میزبان Override نشده) |

## 📂 فایل‌های این جلسه
- [TicketingSystem.Web/Pages/Help/Index.cshtml](../../src/Chapter03.RclDemo/TicketingSystem.Web/Pages/Help/Index.cshtml)
- [TicketingSystem.Web/Pages/Help/Index.cshtml.cs](../../src/Chapter03.RclDemo/TicketingSystem.Web/Pages/Help/Index.cshtml.cs)
- [TicketingSystem.Rcl/Pages/Help/Index.cshtml](../../src/Chapter03.RclDemo/TicketingSystem.Rcl/Pages/Help/Index.cshtml)
- [TicketingSystem.Web/Pages/_ViewStart.cshtml](../../src/Chapter03.RclDemo/TicketingSystem.Web/Pages/_ViewStart.cshtml)
- [TicketingSystem.Web/wwwroot/css/site.css](../../src/Chapter03.RclDemo/TicketingSystem.Web/wwwroot/css/site.css)

## ✅ خلاصه
- فایل‌های پروژه میزبان بر فایل‌های هم‌نام کتابخانه اولویت دارند (Override صفحات، Layoutها و Partialها).
- Override صفحه با ساختن فایل هم‌نام در همان مسیر نسبی پروژه میزبان انجام می‌شود.
- فایل Static کتابخانه را نمی‌توان با همان مسیر `_content` بازنویسی کرد (خطای Build)؛ از CSS بعدی، متغیرهای CSS یا Override Layout استفاده کنید.
