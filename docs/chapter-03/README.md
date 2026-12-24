# فصل سوم: Razor Class Library (۸ جلسه)

در این فصل بخش‌های قابل‌استفاده‌مجدد پروژه تیکت (فصل دوم) را به یک **Razor Class Library** به نام `TicketingSystem.Rcl` منتقل می‌کنیم و با پروژه میزبان `TicketingSystem.Web` از آن استفاده می‌کنیم.

## فهرست جلسات

| # | عنوان | سند | فایل‌های کلیدی |
|---|---|---|---|
| ۱ | معرفی Razor Class Library و کاربردهای آن | [جلسه ۱](01-rcl-intro-use-cases.md) | `TicketingSystem.Rcl.csproj`، `TicketingSystem.Web.csproj` |
| ۲ | ساخت RCL و ارجاع آن به پروژه اصلی | [جلسه ۲](02-create-rcl-project-reference.md) | `TicketingSystemRclExtensions.cs`، `Program.cs` |
| ۳ | انتقال و استفاده مجدد از Layout و Partial Viewها | [جلسه ۳](03-shared-layout-partials.md) | `Pages/Shared/_Layout.cshtml`، `_Toast.cshtml`، `_ValidationScriptsPartial.cshtml` |
| ۴ | ارائه و استفاده از Razor Pageها از طریق کتابخانه | [جلسه ۴](04-rcl-pages-routing.md) | `Pages/Help/Index`، `Pages/Help/Faq` |
| ۵ | مدیریت فایل‌های Static در RCL | [جلسه ۵](05-static-files.md) | `wwwroot/css/library.css`، `wwwroot/js/library.js` |
| ۶ | اولویت‌بندی و سفارشی‌سازی فایل‌های کتابخانه (Override) | [جلسه ۶](06-override-precedence.md) | `TicketingSystem.Web/Pages/Help/Index` |
| ۷ | سناریوهای کاربردی، محدودیت‌ها و نکات معماری RCL | [جلسه ۷](07-use-cases-limitations-architecture.md) | `TicketingSystemRclExtensions.cs`، `_Layout.cshtml` |
| ۸ | انتقال بخش‌های قابل‌استفاده‌مجدد فصل دوم به RCL + جمع‌بندی | [جلسه ۸](08-migrate-ch2-reusable-parts.md) | همه فایل‌های RCL و میزبان |

## ساختار این فصل
```
src/Chapter03.RclDemo/
├── TicketingSystem.Rcl/                 ← کتابخانه (Razor Class Library)
│   ├── Pages/
│   │   ├── _ViewImports.cshtml          ← namespace: TicketingSystem.Rcl.Pages
│   │   ├── _ViewStart.cshtml            ← Layout = "/Pages/Shared/_Layout.cshtml"
│   │   ├── Shared/
│   │   │   ├── _Layout.cshtml           ← Layout مشترک
│   │   │   ├── _Toast.cshtml            ← Partial پیام موفقیت
│   │   │   └── _ValidationScriptsPartial.cshtml
│   │   └── Help/
│   │       ├── Index.cshtml(.cs)        ← صفحه راهنما (قابل Override در میزبان)
│   │       └── Faq.cshtml(.cs)          ← پرسش‌های متداول (مسیر /Help/Faq و /faq)
│   ├── wwwroot/
│   │   ├── css/library.css              ← استایل‌های مشترک
│   │   └── js/library.js                ← اسکریپت عمومی
│   ├── TicketingSystemRclExtensions.cs  ← AddTicketingSharedUi() و LibraryInfo
│   └── TicketingSystem.Rcl.csproj
└── TicketingSystem.Web/                 ← پروژه میزبان (نسخه کامل پروژه فصل دوم + RCL)
    ├── Pages/Help/Index.cshtml(.cs)     ← Override صفحه /Help کتابخانه
    ├── wwwroot/css/site.css             ← فقط استایل‌های اختصاصی میزبان
    └── TicketingSystem.Web.csproj       ← ProjectReference به RCL
```

## اجرای پروژه
```bash
cd src/Chapter03.RclDemo/TicketingSystem.Web
dotnet run
# http://localhost:5103
```

### کاربران نمونه
همانند فصل دوم: `admin / Admin@123` (Admin)، `agent / Agent@123` (Agent)، `user / User@123` و `reza / Reza@123` (User).

## مسیرهای قابل تست
| آدرس | توضیح |
|---|---|
| `/Help` | نسخه Override شده توسط پروژه میزبان |
| `/Help/Faq` و `/faq` | صفحه پرسش‌های متداول از کتابخانه RCL (مسیر سفارشی `/faq` با `AddPageRoute`) |
| `/_content/TicketingSystem.Rcl/css/library.css` | فایل Static کتابخانه |
| `/_content/TicketingSystem.Rcl/js/library.js` | فایل Static کتابخانه |
| `/css/site.css` | فایل Static پروژه میزبان |

## نکات
- اگر فایل‌های `TicketingSystem.Web/Pages/Help/Index.cshtml*` را حذف کنید، مسیر `/Help` نسخه کتابخانه را نمایش می‌دهد (Override).
- فایل Static کتابخانه را نمی‌توان با همان مسیر `_content` در میزبان بازنویسی کرد (خطای Build)؛ به‌جای آن از CSS بعدی یا Override Layout استفاده کنید.
- برای اجرای مطمئن فایل‌های `_content`، پروژه را با `dotnet run` (محیط Development) اجرا کنید یا با `dotnet publish` منتشر کنید.
- کتابخانه به Bootstrap، jQuery و jQuery Validation نیاز دارد که پروژه میزبان در `wwwroot/lib` فراهم می‌کند.
