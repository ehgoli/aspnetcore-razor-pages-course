# جلسه ۸: انتقال بخش‌های قابل‌استفاده‌مجدد پروژه فصل دوم به RCL

## 🎯 هدف این جلسه
- مرور گام‌به‌گام انتقال بخش‌های مشترک پروژه تیکت (فصل دوم) به کتابخانه `TicketingSystem.Rcl`
- مقایسه پروژه فصل دوم با پروژه میزبان فصل سوم
- جمع‌بندی دوره

## 📚 ۱) چه چیزهایی منتقل شد و چه چیزهایی نه؟

### ✅ به کتابخانه RCL منتقل شد (قابل‌استفاده مجدد)
| مورد | منبع در فصل دوم | مقصد در RCL |
|---|---|---|
| Layout اصلی | `Pages/Shared/_Layout.cshtml` | `TicketingSystem.Rcl/Pages/Shared/_Layout.cshtml` |
| Partial اسکریپت‌های اعتبارسنجی | `Pages/Shared/_ValidationScriptsPartial.cshtml` | `TicketingSystem.Rcl/Pages/Shared/_ValidationScriptsPartial.cshtml` |
| Partial نمایش Toast | داخل صفحات (کد تکراری alert) | `TicketingSystem.Rcl/Pages/Shared/_Toast.cshtml` |
| استایل‌های مشترک UI | بخش عمده `wwwroot/css/site.css` | `TicketingSystem.Rcl/wwwroot/css/library.css` |
| اسکریپت عمومی | — (جدید) | `TicketingSystem.Rcl/wwwroot/js/library.js` |
| صفحه‌های راهنما و FAQ | — (جدید، مشترک بین پروژه‌ها) | `TicketingSystem.Rcl/Pages/Help/Index.cshtml`، `Help/Faq.cshtml` |
| ثبت سرویس‌ها و مسیر سفارشی | — (جدید) | `TicketingSystemRclExtensions.cs` (`AddTicketingSharedUi`) |

### ❌ در پروژه میزبان باقی ماند (اختصاصی دامنه تیکت)
| مورد | دلیل |
|---|---|
| مدل‌ها (`Ticket`، `TicketReply`، Enumها) | منطق دامنه و دیتابیس پروژه میزبان است |
| `AppDbContext`، `DbInitializer`، EF Core SQLite | وابسته به دیتابیس و مدل‌های میزبان |
| صفحات `Tickets/*` (Index، Details، Create، Edit، Delete) | به‌شدت وابسته به مدل‌ها و قوانین کسب‌وکار تیکت |
| صفحات `Account/*` و `Errors/StatusCode` | فعلاً اختصاصی همین پروژه در نظر گرفته شده‌اند (در آینده قابل انتقال‌اند) |
| Partialهای `_StatusBadge` و `_PriorityBadge` | به Enumهای `TicketStatus` و `TicketPriority` میزبان وابسته‌اند |
| `site.css` | فقط استایل‌های اختصاصی میزبان (مثل `.host-note`) |
| `Program.cs` میزبان | پیکربندی پروژه میزبان (EF، احراز هویت، Conventionها) |

## 📚 ۲) گام‌های انتقال (چک‌لیست عملی)

### گام ۱: ساخت کتابخانه و ارجاع
```bash
dotnet new razorclasslib -n TicketingSystem.Rcl
cd TicketingSystem.Web
dotnet add reference ../TicketingSystem.Rcl/TicketingSystem.Rcl.csproj
```

### گام ۲: انتقال Layout
1. فایل `_Layout.cshtml` را به `TicketingSystem.Rcl/Pages/Shared/` منتقل کنید.
2. فایل‌های `_ViewImports.cshtml` و `_ViewStart.cshtml` را در `TicketingSystem.Rcl/Pages/` بسازید:
   - `@namespace TicketingSystem.Rcl.Pages`
   - `Layout = "/Pages/Shared/_Layout.cshtml";`
3. در Layout، لینک‌های استایل مشترک را به `/_content/TicketingSystem.Rcl/css/library.css` و اسکریپت را به `/_content/TicketingSystem.Rcl/js/library.js` تغییر دهید.
4. در پروژه میزبان `Pages/Shared/_Layout.cshtml` را حذف کنید و در `Pages/_ViewStart.cshtml` بنویسید:
   ```cshtml
   @{ Layout = "/Pages/Shared/_Layout.cshtml"; }
   ```

### گام ۳: انتقال Partialهای عمومی
- `_ValidationScriptsPartial.cshtml` را از میزبان به `RCL/Pages/Shared/` منتقل کنید (از میزبان حذف شود).
- Partial جدید `_Toast.cshtml` را در `RCL/Pages/Shared/` بسازید و در صفحات میزبان (مثل `Details.cshtml`) از آن استفاده کنید:
  ```cshtml
  <partial name="_Toast" model="Model.Toast" />
  ```

### گام ۴: انتقال فایل‌های Static
1. بخش مشترک `wwwroot/css/site.css` را به `TicketingSystem.Rcl/wwwroot/css/library.css` منتقل کنید.
2. `library.js` را در `TicketingSystem.Rcl/wwwroot/js/` بسازید.
3. در `site.css` میزبان فقط استایل‌های اختصاصی (مثل `.host-note`) را نگه دارید.
4. مطمئن شوید `app.UseStaticFiles()` در `Program.cs` میزبان وجود دارد.

### گام ۵: ساخت صفحات مشترک در RCL
- صفحات `Help/Index` و `Help/Faq` را در `TicketingSystem.Rcl/Pages/Help/` بسازید (namespace `TicketingSystem.Rcl.Pages.Help`).
- برای صفحه FAQ یک مسیر سفارشی در Extension Method ثبت کنید:
  ```csharp
  services.Configure<RazorPagesOptions>(options =>
  {
      options.Conventions.AddPageRoute("/Help/Faq", "faq");
  });
  ```

### گام ۶: Extension Method
- متد `AddTicketingSharedUi` را در RCL بسازید و در `Program.cs` میزبان صدا بزنید:
  ```csharp
  builder.Services.AddTicketingSharedUi();
  ```

### گام ۷: Override در میزبان (اختیاری اما مفید)
- برای نشان دادن قابلیت سفارشی‌سازی، صفحه `Pages/Help/Index.cshtml(.cs)` را در میزبان بسازید تا نسخه میزبان جایگزین نسخه کتابخانه شود (جلسه ۶).

### گام ۸: Build و تست
```bash
cd src/Chapter03.RclDemo/TicketingSystem.Web
dotnet run
```
مسیرهای زیر را بررسی کنید:
- `/` (داشبورد با Layout کتابخانه)
- `/Tickets`، `/Tickets/Details/1`، `/Tickets/Create`، `/Tickets/Edit/1` (همه با Layout و Partialهای RCL)
- `/Help` (نسخه Override میزبان)، `/Help/Faq` و `/faq` (نسخه کتابخانه)
- `/_content/TicketingSystem.Rcl/css/library.css` و `/_content/TicketingSystem.Rcl/js/library.js`
- `/css/site.css` (فایل میزبان)
- لاگین، ثبت پاسخ (نمایش Toast از Partial کتابخانه)، ۴۰۳ و ۴۰۴

## 📚 ۳) تفاوت‌های پروژه فصل دوم و میزبان فصل سوم
| مورد | فصل دوم (`TicketingSystem`) | فصل سوم (`TicketingSystem.Web`) |
|---|---|---|
| Layout | `Pages/Shared/_Layout.cshtml` در خود پروژه | در RCL؛ میزبان Layout ندارد |
| `_Toast` | کد alert مستقیم در صفحات | Partial `_Toast` در RCL |
| `_ValidationScriptsPartial` | در پروژه | در RCL |
| استایل‌ها | همه در `site.css` | مشترک‌ها در `library.css` RCL؛ `site.css` کوچک |
| نام اسمبلی | `TicketingSystem` | `TicketingSystem.Web` (با `RootNamespace=TicketingSystem`) |
| صفحه `/Help` | ندارد | Override صفحه RCL در میزبان |
| خطای ۵۰۰ Production | `/Error` | `/Errors/StatusCode?code=500` |
| پورت پیش‌فرض | 5102 | 5103 |

## 🎓 جمع‌بندی دوره
در این دوره سه گام را طی کردیم:
1. **فصل اول:** همه مفاهیم Razor Pages را از صفر یاد گرفتیم (PageModel، Routing، Handlerها، Resultها، Layout، Partial/ViewComponent/TagHelper، Areas، Model Binding، Validation، PageRemote، Anti-forgery، CRUD با EF Core، Filters، Conventions، Authorization و صفحات خطا).
2. **فصل دوم:** این مفاهیم را در یک پروژه واقعی سیستم تیکت با سه نقش، جست‌وجو، صفحه‌بندی، مکاتبات، یادداشت داخلی و فیلترها پیاده کردیم.
3. **فصل سوم:** بخش‌های قابل‌استفاده‌مجدد پروژه را به یک **Razor Class Library** منتقل کردیم و یاد گرفتیم چگونه کتابخانه را در پروژه میزبان استفاده، سفارشی و Override کنیم.

## 📂 فایل‌های این جلسه
- [TicketingSystem.Rcl (کتابخانه)](../../src/Chapter03.RclDemo/TicketingSystem.Rcl/TicketingSystemRclExtensions.cs)
- [TicketingSystem.Web/Program.cs](../../src/Chapter03.RclDemo/TicketingSystem.Web/Program.cs)
- [TicketingSystem.Web/Pages/_ViewStart.cshtml](../../src/Chapter03.RclDemo/TicketingSystem.Web/Pages/_ViewStart.cshtml)
- [TicketingSystem.Web/Pages/Tickets/Details.cshtml](../../src/Chapter03.RclDemo/TicketingSystem.Web/Pages/Tickets/Details.cshtml)
- [TicketingSystem.Web/Pages/Help/Index.cshtml](../../src/Chapter03.RclDemo/TicketingSystem.Web/Pages/Help/Index.cshtml)
- [TicketingSystem.Web/wwwroot/css/site.css](../../src/Chapter03.RclDemo/TicketingSystem.Web/wwwroot/css/site.css)

## ✅ خلاصه
- Layout، Partialهای عمومی، استایل‌های مشترک و صفحات عمومی را به RCL منتقل کردیم.
- مدل‌های دامنه، DbContext، صفحات تیکت و Partialهای وابسته به مدل‌های میزبان را در خود میزبان نگه داشتیم.
- پروژه میزبان فقط با `ProjectReference` و `AddTicketingSharedUi()` از کتابخانه استفاده می‌کند.
