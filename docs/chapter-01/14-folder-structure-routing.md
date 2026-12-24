# جلسه ۱۴: ساختار پوشه‌ها و مسیریابی صفحات در Razor Pages

## 🎯 هدف این جلسه
- فهم دقیق رابطه بین ساختار پوشه‌ها و آدرس صفحات
- شناخت قواعد `Index` و زیرپوشه‌ها

## 📚 قاعده اصلی
آدرس هر صفحه = مسیر فایل `.cshtml` نسبت به پوشه `Pages` بدون پسوند فایل.

```
Pages/
├── Index.cshtml              →  /            (و /Index)
├── About.cshtml              →  /About
├── HandlersDemo.cshtml       →  /HandlersDemo
├── Products/
│   ├── Index.cshtml          →  /Products   (و /Products/Index)
│   ├── Details.cshtml        →  /Products/Details/{id}
│   ├── Create.cshtml         →  /Products/Create
│   ├── Edit.cshtml           →  /Products/Edit/{id}
│   └── Delete.cshtml         →  /Products/Delete/{id}
├── Account/
│   ├── Login.cshtml          →  /Account/Login
│   └── Profile.cshtml        →  /Account/Profile
├── Help/
│   └── Index.cshtml          →  /Help       (و /Help/Index)
└── Errors/
    └── StatusCode.cshtml     →  /Errors/StatusCode
```

## 🔑 چند نکته مهم
- فایل `Index.cshtml` در هر پوشه، یک سطح از آدرس را حذف می‌کند: `Products/Index` → `/Products`.
- پوشه `Shared` برای صفحات مشترک (Layout، Partialها) است و آدرس مستقیم ندارد؛ چون فایل‌هایش با `_` شروع می‌شوند یا در `Shared` هستند و به‌عنوان صفحه محسوب نمی‌شوند (البته هر فایل `.cshtml` که `@page` نداشته باشد صفحه نیست؛ `Shared` هم به‌صورت پیش‌فرض در مسیرها نیست).
- فایل‌هایی که با `_` شروع می‌شوند (مثل `_Layout.cshtml`، `_ProductCard.cshtml`) صفحه نیستند و آدرس ندارند.
- فایل‌های خارج از پوشه `Pages` (مثل `ViewComponents` و `TagHelpers`) آدرس ندارند.
- برای Organized بودن صفحات مرتبط را در یک پوشه قرار دهید (مثل `Products`, `Account`, `Requests`).
- لینک‌دهی بین صفحات با `asp-page` نسبت به ریشه پوشه `Pages` است:
```cshtml
<a asp-page="/Products/Index">محصولات</a>
<a asp-page="/Help/Index">راهنما</a>
```

## 💻 مثال: صفحه Help/Index
در `Pages/Help/Index.cshtml`، جدول مسیرها و توضیح `@page` قرار دارد. این فایل با آدرس `/Help` و `/Help/Index` در دسترس است.

## 📂 فایل‌های این جلسه
- [Pages/Help/Index.cshtml](../../src/Chapter01.RazorPagesDemo/Pages/Help/Index.cshtml)
- [Pages/Help/Index.cshtml.cs](../../src/Chapter01.RazorPagesDemo/Pages/Help/Index.cshtml.cs)
- [Pages/Products/Index.cshtml](../../src/Chapter01.RazorPagesDemo/Pages/Products/Index.cshtml)
- [Pages/Shared/_Layout.cshtml](../../src/Chapter01.RazorPagesDemo/Pages/Shared/_Layout.cshtml)

## ✅ خلاصه
- آدرس صفحه از مسیر فایل `.cshtml` در پوشه `Pages` ساخته می‌شود.
- `Index.cshtml` آدرس پیش‌فرض پوشه است.
- فایل‌های `Shared` و فایل‌های شروع‌شونده با `_` صفحه نیستند.
