# جلسه ۱: معرفی دوره و بررسی تاریخچه Razor Pages

## 🎯 هدف این جلسه
- آشنایی با هدف دوره و پیش‌نیازهای آن
- آشنایی با تاریخچه و دلیل به‌وجود آمدن Razor Pages

## 📚 تاریخچه به زبان ساده

**Razor** یک موتور قالب‌بندی (View Engine) در ASP.NET است که به ما اجازه می‌دهد کد HTML را با کد C# ترکیب کنیم. برای مثال:

```cshtml
<h1>سلام @User.Identity?.Name</h1>
```

در ASP.NET MVC کلاسیک، ساخت هر صفحه معمولاً سه بخش داشت:
Controller + Action + View. برای صفحات ساده مثل «تماس با ما» یا «درباره ما» هم باید یک Controller و یک Action می‌ساختیم.

برای حل همین مشکل، تیم ASP.NET Core در سال ۲۰۱۷ (همراه با **ASP.NET Core 2.0**) قابلیت **Razor Pages** را معرفی کرد. ایده ساده بود:

> هر صفحه یک فایل `.cshtml` (شکل صفحه) و یک فایل `.cshtml.cs` (منطق صفحه) دارد.

Razor Pages بر پایه همان Razor و همان امکانات ASP.NET Core ساخته شده است؛ یعنی هر چیزی که در MVC یاد گرفته‌اید (Routing، Model Binding، Validation، Dependency Injection، EF Core و ...) در Razor Pages هم کار می‌کند.

## 🕰️ خط زمانی کوتاه
| نسخه | اتفاق مهم |
|---|---|
| ASP.NET Core 2.0 | معرفی Razor Pages |
| ASP.NET Core 2.1 | بهبودها و پشتیبانی بهتر از Page Handlerها |
| ASP.NET Core 3.x به بعد | Razor Pages به گزینه پیش‌فرض قالب‌های پروژه تبدیل شد |
| .NET 5 تا .NET 10 | بهبودهای مداوم در Page Filterها، Static Assets و ... |

## 🎯 هدف عملی دوره
در این دوره یک پروژه واقعی به نام **سیستم مدیریت تیکت (Ticketing System)** می‌سازیم و در فصل آخر بخش‌های قابل‌استفاده‌مجدد آن را به یک **Razor Class Library (RCL)** منتقل می‌کنیم.

## 📂 فایل‌های مرتبط
- [سرفصل دوره (Document.pdf)](../../Document.pdf)
- [فایل Program.cs پروژه دمو](../../src/Chapter01.RazorPagesDemo/Program.cs)

## ✅ خلاصه
- Razor Pages از ASP.NET Core 2.0 به بعد در دسترس است.
- هدف آن ساده‌تر کردن ساخت صفحات وب بدون حذف امکانات MVC است.
- همه مفاهیم MVC (Routing، Binding، Validation، DI) در Razor Pages هم وجود دارند.
