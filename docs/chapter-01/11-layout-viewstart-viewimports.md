# جلسه ۱۱: کار با Layout، فایل‌های `_ViewStart.cshtml` و `_ViewImports.cshtml`

## 🎯 هدف این جلسه
- ساخت قالب مشترک (Layout) برای همه صفحات
- استفاده از `_ViewStart` برای تعیین Layout پیش‌فرض
- استفاده از `_ViewImports` برای usingها و Tag Helperهای مشترک

## 📚 سه فایل مهم

### ۱) Layout: `Pages/Shared/_Layout.cshtml`
قالب اصلی سایت است که دور محتوای همه صفحات قرار می‌گیرد (هدر، منو، فوتر، فایل‌های css و js).

```cshtml
<!DOCTYPE html>
<html lang="fa" dir="rtl">
<head>
    <title>@ViewData["Title"] - آموزش Razor Pages</title>
    <link rel="stylesheet" href="~/lib/bootstrap/bootstrap.rtl.min.css" />
</head>
<body>
    <partial name="_LoginPartial" />

    <main class="container">
        @RenderBody()   @* محتوای صفحه اینجا قرار می‌گیرد *@
    </main>

    <script src="~/lib/bootstrap/bootstrap.bundle.min.js"></script>
    @await RenderSectionAsync("Scripts", required: false)
</body>
</html>
```

- `@RenderBody()` محل قرارگیری محتوای صفحه است.
- `@RenderSectionAsync("Scripts", required: false)` بخش اختیاری برای اسکریپت‌های مخصوص هر صفحه (مثل Validation).

### ۲) `_ViewStart.cshtml`
در پوشه `Pages` قرار دارد و Layout پیش‌فرض را برای همه صفحات (و زیرپوشه‌ها) تعیین می‌کند:

```cshtml
@{
    Layout = "_Layout";
}
```

اگر صفحه‌ای بخواهد Layout دیگری داشته باشد، می‌تواند در ابتدای خودش مقدار `Layout` را تغییر دهد.

### ۳) `_ViewImports.cshtml`
usingها، namespace و Tag Helperهای مشترک را برای همه صفحات تعریف می‌کند:

```cshtml
@using RazorPagesDemo
@using RazorPagesDemo.Models
@namespace RazorPagesDemo.Pages
@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers
@addTagHelper *, RazorPagesDemo   @* فعال‌سازی Tag Helperهای سفارشی پروژه *@
```

## 💻 تنظیم عنوان صفحه
در هر صفحه:
```cshtml
@{
    ViewData["Title"] = "فهرست محصولات";
}
```
و در Layout: `<title>@ViewData["Title"] - آموزش Razor Pages</title>`

## 📂 فایل‌های این جلسه
- [Pages/Shared/_Layout.cshtml](../../src/Chapter01.RazorPagesDemo/Pages/Shared/_Layout.cshtml)
- [Pages/_ViewStart.cshtml](../../src/Chapter01.RazorPagesDemo/Pages/_ViewStart.cshtml)
- [Pages/_ViewImports.cshtml](../../src/Chapter01.RazorPagesDemo/Pages/_ViewImports.cshtml)
- [Pages/Shared/_LoginPartial.cshtml](../../src/Chapter01.RazorPagesDemo/Pages/Shared/_LoginPartial.cshtml)

## ✅ خلاصه
- Layout قالب مشترک همه صفحات است و محتوا با `@RenderBody()` قرار می‌گیرد.
- `_ViewStart` Layout پیش‌فرض را تعیین می‌کند.
- `_ViewImports` usingها و Tag Helperها را به‌صورت سراسری فعال می‌کند.
