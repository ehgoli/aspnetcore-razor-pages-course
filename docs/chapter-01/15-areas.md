# جلسه ۱۵: استفاده از Area در Razor Pages

## 🎯 هدف این جلسه
- ساخت بخش‌های جداگانه (Area) مثل پنل مدیریت
- لینک‌دهی به صفحات Area و برگشت به صفحات اصلی

## 📚 Area چیست؟
Area یک پوشه‌بندی برای بخش‌های بزرگ پروژه است؛ مثلاً بخش «مدیریت» (`Admin`) از بخش کاربران عادی جدا می‌شود. هر Area پوشه `Pages`، `_ViewImports` و `_ViewStart` مخصوص خودش را دارد.

## 📁 ساختار Area در پروژه دمو
```
Areas/
└── Admin/
    └── Pages/
        ├── _ViewImports.cshtml     ← namespace: RazorPagesDemo.Areas.Admin.Pages + Tag Helperها
        ├── _ViewStart.cshtml       ← Layout = "/Pages/Shared/_Layout.cshtml"
        └── Index.cshtml(.cs)       ← آدرس: /Admin  (و /Admin/Index)
```

## 💻 نکات کد

### ۱) `_ViewImports` مخصوص Area
فایل `_ViewImports.cshtml` پوشه `Pages` اصلی به Areaها نمی‌رسد؛ پس Area باید فایل مخصوص خود را داشته باشد:
```cshtml
@using RazorPagesDemo
@using RazorPagesDemo.Models
@namespace RazorPagesDemo.Areas.Admin.Pages
@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers
@addTagHelper *, RazorPagesDemo
```

### ۲) `_ViewStart` مخصوص Area
```cshtml
@{
    Layout = "/Pages/Shared/_Layout.cshtml";
}
```
چون Layout اصلی در Area نیست، مسیر کامل آن را می‌دهیم.

### ۳) لینک‌دهی به Area و از Area به بیرون
```cshtml
@* به صفحه داخل Area: *@
<a asp-area="Admin" asp-page="/Index">پنل مدیریت</a>

@* از داخل Area به صفحه اصلی سایت (باید area را خالی بگذاریم): *@
<a asp-area="" asp-page="/Products/Index">مدیریت محصولات</a>
```

### ۴) صفحه Area به چه آدرسی باز می‌شود؟
صفحه `Areas/Admin/Pages/Index.cshtml` با آدرس `/Admin` باز می‌شود. الگوی کلی: `/{AreaName}/{PagePath}`.

## 🔒 محدود کردن دسترسی
در `Areas/Admin/Pages/Index.cshtml.cs`:
```csharp
[Authorize(Roles = "Admin")]
public class IndexModel : PageModel
{
    // آمار محصولات و درخواست‌ها
}
```
کاربر مهمان به صفحه ورود و کاربر عادی (نقش User) به صفحه AccessDenied (کد ۴۰۳) هدایت می‌شود.

## 📂 فایل‌های این جلسه
- [Areas/Admin/Pages/Index.cshtml](../../src/Chapter01.RazorPagesDemo/Areas/Admin/Pages/Index.cshtml)
- [Areas/Admin/Pages/Index.cshtml.cs](../../src/Chapter01.RazorPagesDemo/Areas/Admin/Pages/Index.cshtml.cs)
- [Areas/Admin/Pages/_ViewImports.cshtml](../../src/Chapter01.RazorPagesDemo/Areas/Admin/Pages/_ViewImports.cshtml)
- [Areas/Admin/Pages/_ViewStart.cshtml](../../src/Chapter01.RazorPagesDemo/Areas/Admin/Pages/_ViewStart.cshtml)

## ✅ خلاصه
- Area برای جداسازی بخش‌های بزرگ برنامه استفاده می‌شود.
- هر Area فایل‌های `_ViewImports` و `_ViewStart` مخصوص خود را دارد.
- در لینک‌ها با `asp-area` معلوم می‌کنیم به کدام Area می‌رویم (`asp-area=""` یعنی بخش اصلی).
