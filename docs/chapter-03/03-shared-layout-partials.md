# جلسه ۳: انتقال و استفاده مجدد از Layout و Partial Viewها

## 🎯 هدف این جلسه
- انتقال Layout مشترک به کتابخانه RCL
- انتقال Partial Viewهای عمومی (`_Toast` و `_ValidationScriptsPartial`) به RCL
- استفاده پروژه میزبان از Layout و Partialهای کتابخانه

## 📚 ۱) فایل‌های `_ViewStart` و `_ViewImports` داخل کتابخانه
هر پوشه‌ای که صفحات Razor دارد باید `_ViewImports` (برای usingها و Tag Helperها) و در صورت نیاز `_ViewStart` (برای Layout پیش‌فرض) داشته باشد. این فایل‌ها به پوشه‌های زیرمجموعه هم اعمال می‌شوند.

`TicketingSystem.Rcl/Pages/_ViewImports.cshtml`:
```cshtml
@using TicketingSystem.Rcl
@namespace TicketingSystem.Rcl.Pages
@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers
```

`TicketingSystem.Rcl/Pages/_ViewStart.cshtml`:
```cshtml
@{
    Layout = "/Pages/Shared/_Layout.cshtml";
}
```

## 📚 ۲) Layout مشترک در کتابخانه
فایل `TicketingSystem.Rcl/Pages/Shared/_Layout.cshtml` قالب اصلی سایت است:
- راست‌به‌چپ و فارسی (`<html lang="fa" dir="rtl">`)
- Bootstrap RTL از `~/lib/bootstrap/bootstrap.rtl.min.css` (تأمین‌شده توسط پروژه میزبان)
- استایل‌های مشترک کتابخانه از `/_content/TicketingSystem.Rcl/css/library.css`
- استایل‌های اختصاصی میزبان از `~/css/site.css`
- منوی ناوبری: داشبورد، تیکت‌ها، ثبت تیکت جدید، راهنما (`/Help/Index`) و پرسش‌های متداول (`/Help/Faq`)
- نمایش نام و نقش کاربر واردشده و فرم خروج
- `@RenderBody()` برای محتوای صفحات
- اسکریپت‌های `library.js` از کتابخانه و `site.js` از میزبان
- `@await RenderSectionAsync("Scripts", required: false)` برای اسکریپت‌های مخصوص صفحات

```cshtml
<link rel="stylesheet" href="~/lib/bootstrap/bootstrap.rtl.min.css" />
<link rel="stylesheet" href="/_content/TicketingSystem.Rcl/css/library.css" />
<link rel="stylesheet" href="~/css/site.css" asp-append-version="true" />
...
<main class="container py-4 flex-grow-1">
    @RenderBody()
</main>
...
<script src="/_content/TicketingSystem.Rcl/js/library.js"></script>
<script src="~/js/site.js" asp-append-version="true"></script>
@await RenderSectionAsync("Scripts", required: false)
```

## 📚 ۳) Partialهای مشترک در کتابخانه
### الف) `_Toast.cshtml` — نمایش پیام موفقیت
```cshtml
@model string?
@if (!string.IsNullOrEmpty(Model))
{
    <div class="alert alert-success alert-dismissible fade show" role="alert">
        @Model
        <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="بستن"></button>
    </div>
}
```
استفاده در هر صفحه (هم در صفحات RCL و هم در پروژه میزبان):
```cshtml
<partial name="_Toast" model="Model.Toast" />
```
مثلاً در `Pages/Tickets/Details.cshtml` پروژه میزبان:
```cshtml
@* این Partial از کتابخانه RCL می‌آید *@
<partial name="_Toast" model="Model.Toast" />
```

### ب) `_ValidationScriptsPartial.cshtml` — اسکریپت‌های اعتبارسنجی
```cshtml
<script src="~/lib/jquery-validation/jquery.validate.min.js"></script>
<script src="~/lib/jquery-validation-unobtrusive/jquery.validate.unobtrusive.min.js"></script>
```
در صفحاتی که فرم دارند:
```cshtml
@section Scripts {
    <partial name="_ValidationScriptsPartial" />
}
```
این Partial هم از RCL پیدا می‌شود و پروژه میزبان نیازی به کپی آن ندارد.

## 📚 ۴) پروژه میزبان چطور از Layout کتابخانه استفاده می‌کند؟
پروژه میزبان (`TicketingSystem.Web`) **هیچ فایل `Pages/Shared/_Layout.cshtml` ندارد**. در عوض `Pages/_ViewStart.cshtml` آن به Layout کتابخانه اشاره می‌کند:
```cshtml
@{
    Layout = "/Pages/Shared/_Layout.cshtml";
}
```
Razor هنگام جست‌وجوی Layout، مسیر را در پروژه میزبان و کتابخانه‌های ارجاع‌شده (RCL) می‌گردد و `Pages/Shared/_Layout.cshtml` را از `TicketingSystem.Rcl` پیدا می‌کند.

همچنین `Pages/_ViewImports.cshtml` پروژه میزبان:
```cshtml
@using TicketingSystem
@using TicketingSystem.Models
@using TicketingSystem.Pages
@using TicketingSystem.Rcl
@namespace TicketingSystem.Pages
@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers
```

### تقسیم مسئولیت‌ها
| فایل | محل | دلیل |
|---|---|---|
| `_Layout.cshtml` | RCL | قالب کلی بین پروژه‌ها مشترک است |
| `_Toast.cshtml` | RCL | Partial عمومی و بدون وابستگی به مدل‌های میزبان |
| `_ValidationScriptsPartial.cshtml` | RCL | همه پروژه‌ها به آن نیاز دارند |
| `_StatusBadge.cshtml` و `_PriorityBadge.cshtml` | میزبان | به Enumهای `TicketStatus` و `TicketPriority` پروژه میزبان وابسته‌اند |
| `wwwroot/css/site.css` | میزبان | فقط استایل‌های اختصاصی میزبان (مثل `.host-note`) |

> ⚠️ نکته: Partialهایی که به مدل‌ها یا Enumهای پروژه میزبان وابسته‌اند (مثل `_StatusBadge`) نباید بدون انتقال مدل‌ها به RCL منتقل شوند؛ وگرنه کتابخانه به پروژه میزبان وابسته می‌شود (وابستگی برعکس و اشتباه).

## 📂 فایل‌های این جلسه
- [TicketingSystem.Rcl/Pages/_ViewStart.cshtml](../../src/Chapter03.RclDemo/TicketingSystem.Rcl/Pages/_ViewStart.cshtml)
- [TicketingSystem.Rcl/Pages/_ViewImports.cshtml](../../src/Chapter03.RclDemo/TicketingSystem.Rcl/Pages/_ViewImports.cshtml)
- [TicketingSystem.Rcl/Pages/Shared/_Layout.cshtml](../../src/Chapter03.RclDemo/TicketingSystem.Rcl/Pages/Shared/_Layout.cshtml)
- [TicketingSystem.Rcl/Pages/Shared/_Toast.cshtml](../../src/Chapter03.RclDemo/TicketingSystem.Rcl/Pages/Shared/_Toast.cshtml)
- [TicketingSystem.Rcl/Pages/Shared/_ValidationScriptsPartial.cshtml](../../src/Chapter03.RclDemo/TicketingSystem.Rcl/Pages/Shared/_ValidationScriptsPartial.cshtml)
- [TicketingSystem.Web/Pages/_ViewStart.cshtml](../../src/Chapter03.RclDemo/TicketingSystem.Web/Pages/_ViewStart.cshtml)
- [TicketingSystem.Web/Pages/_ViewImports.cshtml](../../src/Chapter03.RclDemo/TicketingSystem.Web/Pages/_ViewImports.cshtml)
- [TicketingSystem.Web/Pages/Tickets/Details.cshtml](../../src/Chapter03.RclDemo/TicketingSystem.Web/Pages/Tickets/Details.cshtml)

## ✅ خلاصه
- Layout و Partialهای عمومی در پوشه `Pages/Shared` کتابخانه قرار می‌گیرند.
- پروژه میزبان با `Layout = "/Pages/Shared/_Layout.cshtml"` در `_ViewStart` از Layout کتابخانه استفاده می‌کند.
- Partialهای وابسته به مدل‌های میزبان باید در خود میزبان بمانند.
