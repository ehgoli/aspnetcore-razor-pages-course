# آموزش Razor Pages در ASP.NET Core

مخزن آموزشی دوره **Razor Pages در ASP.NET Core** به زبان فارسی و به زبان ساده. این دوره بر اساس سرفصل‌های فایل [`Document.pdf`](Document.pdf) تهیه شده و شامل سه فصل است:

1. **فصل اول (۳۲ جلسه):** مبانی Razor Pages از صفر — از تاریخچه و ساخت اولین پروژه تا CRUD با EF Core، Page Filterها، Conventionها، احراز هویت و صفحات خطای سفارشی.
2. **فصل دوم (۱۲ جلسه):** پروژه عملی **سیستم مدیریت تیکت (Ticketing System)** با پیاده‌سازی همه مفاهیم فصل اول.
3. **فصل سوم (۸ جلسه):** انتقال بخش‌های قابل‌استفاده‌مجدد پروژه به **Razor Class Library (RCL)** و استفاده از آن در پروژه میزبان.

## پیش‌نیازها

- آشنایی مقدماتی با ASP.NET Core MVC (Routing، Model Binding، Validation، Dependency Injection، EF Core)
- نصب **.NET SDK 10** (پروژه‌ها روی `net10.0` هدف‌گذاری شده‌اند)

## ساختار مخزن

```text
.
├── Document.pdf                   ← سرفصل دوره
├── README.md                      ← معرفی دوره و راهنمای اجرا
├── CONTRIBUTING.md                ← راهنمای مشارکت
├── CHANGELOG.md                   ← تاریخچه تغییرات و امکانات جدید
├── LICENSE                        ← مجوز پروژه (MIT)
├── assets/                        ← تصاویر و اسکرین‌شات‌های دوره
├── .gitignore
├── docs/
│   ├── chapter-01/                ← ۳۲ جلسه + README فهرست
│   ├── chapter-02/                ← ۱۲ جلسه + README فهرست
│   └── chapter-03/                ← ۸ جلسه + README فهرست
└── src/
    ├── RazorPagesCourse.sln
    ├── Chapter01.RazorPagesDemo/  ← پروژه دمو فصل اول (نمونه هر جلسه)
    ├── Chapter02.TicketingSystem/ ← پروژه سیستم تیکت فصل دوم
    └── Chapter03.RclDemo/
        ├── TicketingSystem.Rcl/   ← کتابخانه RCL (Layout، Partialها، صفحات راهنما، فایل‌های Static)
        └── TicketingSystem.Web/   ← پروژه میزبان فصل سوم (نسخه فصل دوم + ارجاع به RCL)
```

## مستندات دوره

- 📘 [فصل اول: مبانی Razor Pages (۳۲ جلسه)](docs/chapter-01/README.md)
- 📗 [فصل دوم: پروژه سیستم تیکت (۱۲ جلسه)](docs/chapter-02/README.md)
- 📙 [فصل سوم: Razor Class Library (۸ جلسه)](docs/chapter-03/README.md)

هر جلسه یک فایل Markdown جداگانه در پوشه فصل مربوطه دارد و در انتهای هر سند، لینک فایل‌های سورس مرتبط آمده است. همه سورس‌ها با کامنت‌های انگلیسی روان توضیح داده شده‌اند.

## اجرای پروژه‌ها

ابتدا مخزن را Clone کنید و داخل پوشه `src` بروید (یا مسیر پروژه را مستقیم بدهید):

| پروژه | دستور اجرا | آدرس پیش‌فرض | کاربران نمونه |
| --- | --- | --- | --- |
| دموی فصل اول | `cd src/Chapter01.RazorPagesDemo && dotnet run` | http://localhost:5101 | `admin / Admin@123` (Admin)، `user / User@123` (User) |
| سیستم تیکت فصل دوم | `cd src/Chapter02.TicketingSystem && dotnet run` | http://localhost:5102 | `admin / Admin@123` (Admin)، `agent / Agent@123` (Agent)، `user / User@123` و `reza / Reza@123` (User) |
| میزبان فصل سوم | `cd src/Chapter03.RclDemo/TicketingSystem.Web && dotnet run` | http://localhost:5103 | همان کاربران فصل دوم |

### ساخت کل Solution

```bash
cd src
dotnet build RazorPagesCourse.sln
```

### پورت‌ها و تنظیمات

- پورت‌های HTTP در `Properties/launchSettings.json` هر پروژه تنظیم شده‌اند (5101، 5102 و 5103) و پورت‌های HTTPS اختیاری هستند.
- پروژه‌های فصل دوم و سوم در اولین اجرا فایل دیتابیس SQLite (`ticketing.db`) را می‌سازند و با داده‌های نمونه پر می‌کنند. برای شروع از دیتابیس خام، فایل‌های `ticketing.db*` را حذف کنید.

## نکات مهم

- **دیتابیس:** برای سادگی و تمرکز روی Razor Pages، از `EnsureCreated()` و `DbInitializer.Seed` استفاده شده است، نه Migrations. در پروژه‌های واقعی از EF Core Migrations استفاده کنید.
- **کاربران نمونه:** کاربران و رمزهای نمونه در حافظه/کد ذخیره شده‌اند و **فقط جنبه آموزشی** دارند. در پروژه واقعی از ASP.NET Core Identity استفاده کنید.
- **اعتبارسنجی:** اعتبارسنجی سمت کاربر (jQuery Validation و `PageRemote`) مکمل اعتبارسنجی سمت سرور است؛ اعتبارسنجی سمت سرور همیشه برقرار است.
- **فایل‌های Static کتابخانه RCL:** فایل‌های `/_content/TicketingSystem.Rcl/...` در محیط Development و با اجرای پروژه از طریق `dotnet run` یا `dotnet publish` در دسترس هستند.
- **پروژه دموی فصل اول:** صفحه خطای ۵۰۰ (`/Error`) در آن پیاده‌سازی نشده است؛ در محیط Production خطاهای پیش‌بینی‌نشده به `/Error` هدایت می‌شوند.

## 🤝 مشارکت

خوشحال می‌شویم در بهتر شدن این دوره مشارکت کنید! از اصلاح غلط املایی در مستندات تا اضافه کردن مثال، رفع باگ و افزودن امکانات جدید، همه کمک‌ها ارزشمند هستند.

- راهنمای کامل مشارکت: [`CONTRIBUTING.md`](CONTRIBUTING.md)
- گزارش مشکل یا پیشنهاد: بخش Issues همین مخزن در GitHub

## 🔄 بروزرسانی‌ها و امکانات جدید

این نسخه بر مبنای **.NET 10** آماده شده است. با انتشار نسخه‌های جدید .NET یا اضافه شدن قابلیت‌های تازه Razor Pages، امکانات و مباحث جدید نیز به دوره اضافه می‌شوند. همه تغییرات مهم و امکانات اضافه‌شده در فایل [`CHANGELOG.md`](CHANGELOG.md) ثبت می‌شود تا از روند بروزرسانی دوره باخبر بمانید.

برای اضافه کردن قابلیت جدید:

1. ابتدا یک Issue برای هم‌فکری باز کنید.
2. تغییرات را در `src/` و `docs/` هماهنگ با هم اعمال کنید.
3. تغییرات مهم را در بخش `[Unreleased]` فایل `CHANGELOG.md` ثبت کنید.
4. طبق گردش کار [`CONTRIBUTING.md`](CONTRIBUTING.md) یک Pull Request ارسال کنید.

## فهرست سریع جلسات

- **فصل اول:** ۱. تاریخچه · ۲. مقایسه با MVC · ۳. اولین پروژه · ۴. فعال‌سازی · ۵. PageModel · ۶. چرخه حیات · ۷. مسیریابی و MVC · ۸. مسیر سفارشی · ۹. Page Handler · ۱۰. Resultها · ۱۱. Layout و ViewStart/ViewImports · ۱۲. ViewData و TempData · ۱۳. Partial/ViewComponent/TagHelper · ۱۴. ساختار پوشه‌ها · ۱۵. Area · ۱۶. Model Binding · ۱۷. ModelState و Validation · ۱۸. PageRemote · ۱۹. Anti-forgery · ۲۰. CRUD و SQLite · ۲۱. فهرست و جزئیات · ۲۲. مدیریت خطاها · ۲۳. جست‌وجو · ۲۴. افزودن و ویرایش · ۲۵. حذف · ۲۶. چندمرحله‌ای و چند Handler · ۲۷. Page Filter و چرخه حیات · ۲۸. فیلترهای اختصاصی · ۲۹. دامنه و ثبت فیلترها · ۳۰. Conventionها · ۳۱. مدیریت دسترسی‌ها · ۳۲. پاسخ‌های 403 و 404
- **فصل دوم:** ۱. معرفی پروژه · ۲. مدل داده و EF Core · ۳. داشبورد · ۴. احراز هویت و نقش‌ها · ۵. فهرست، فیلتر و صفحه‌بندی · ۶. جست‌وجو · ۷. جزئیات و مکاتبات · ۸. ثبت تیکت · ۹. ویرایش · ۱۰. حذف و کنترل دسترسی · ۱۱. صفحات خطای سفارشی · ۱۲. Page Filter و Conventionها
- **فصل سوم:** ۱. معرفی RCL · ۲. ساخت RCL و ارجاع · ۳. Layout و Partialها · ۴. صفحات RCL · ۵. فایل‌های Static · ۶. اولویت و Override · ۷. سناریوها و محدودیت‌ها · ۸. انتقال بخش‌های قابل‌استفاده‌مجدد

---

✍️ تهیه‌شده توسط **احسان گلی** — دوره آموزشی Razor Pages در ASP.NET Core
