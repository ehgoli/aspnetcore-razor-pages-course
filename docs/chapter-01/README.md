# فصل اول: مبانی Razor Pages (۳۲ جلسه)

در این فصل مفاهیم Razor Pages را از صفر و به زبان ساده یاد می‌گیریم. پروژه عملی این فصل `src/Chapter01.RazorPagesDemo` است که برای هر جلسه یک نمونه قابل اجرا دارد.

## فهرست جلسات

| # | عنوان | سند | نمونه کد مرتبط |
|---|---|---|---|
| ۱ | معرفی دوره و بررسی تاریخچه Razor Pages | [جلسه ۱](01-intro-history.md) | `Program.cs` |
| ۲ | مقایسه معماری Razor Pages با MVC؛ مزایا و معایب | [جلسه ۲](02-razor-pages-vs-mvc.md) | `Pages/Account/Login`، `Controllers/StatusController.cs` |
| ۳ | ایجاد اولین پروژه Razor Pages و بررسی ساختار آن | [جلسه ۳](03-first-project.md) | `Pages/Index`، `Pages/Shared/_Layout` |
| ۴ | فعال‌سازی Razor Pages در پروژه | [جلسه ۴](04-enable-razor-pages.md) | `Program.cs` |
| ۵ | درک عمیق Page Model و آشنایی با فایل `.cshtml.cs` | [جلسه ۵](05-page-model.md) | `Pages/About`، `Pages/Feedback/Create` |
| ۶ | چرخه حیات Razor Pages | [جلسه ۶](06-lifecycle.md) | `Pages/Products/Details`، `Pages/HandlersDemo` |
| ۷ | مسیریابی در Razor Pages و استفاده همزمان با MVC | [جلسه ۷](07-routing-and-mvc.md) | `Program.cs`، `Controllers/StatusController.cs` |
| ۸ | ساخت مسیرهای سفارشی و پارامترهای ورودی صفحات | [جلسه ۸](08-custom-routes-parameters.md) | `Pages/Products/Details`، `Pages/About` |
| ۹ | آشنایی با Page Handler | [جلسه ۹](09-page-handlers.md) | `Pages/HandlersDemo`، `Pages/ResultsDemo` |
| ۱۰ | آشنایی با انواع خروجی‌ها و Resultها در ASP.NET Core | [جلسه ۱۰](10-results.md) | `Pages/ResultsDemo` |
| ۱۱ | کار با Layout، `_ViewStart.cshtml` و `_ViewImports.cshtml` | [جلسه ۱۱](11-layout-viewstart-viewimports.md) | `Pages/Shared/_Layout.cshtml`، `Pages/_ViewStart.cshtml`، `Pages/_ViewImports.cshtml` |
| ۱۲ | انتقال داده با ViewData و TempData | [جلسه ۱۲](12-viewdata-tempdata.md) | `Pages/ViewDataDemo`، `Pages/Requests/New` |
| ۱۳ | Partial View، View Component و Tag Helper | [جلسه ۱۳](13-partial-viewcomponent-taghelper.md) | `Pages/PartialsDemo`، `TagHelpers/`، `ViewComponents/` |
| ۱۴ | ساختار پوشه‌ها و مسیریابی صفحات در Razor Pages | [جلسه ۱۴](14-folder-structure-routing.md) | `Pages/` |
| ۱۵ | استفاده از Area در Razor Pages | [جلسه ۱۵](15-areas.md) | `Areas/Admin/` |
| ۱۶ | Model Binding و نحوه دریافت و ارسال اطلاعات به صفحه | [جلسه ۱۶](16-model-binding.md) | `Pages/Feedback/Create`، `InputModels/` |
| ۱۷ | مدیریت ModelState و اعتبارسنجی مقادیر ورودی | [جلسه ۱۷](17-modelstate-validation.md) | `Models/Product.cs`، `Pages/Feedback/Create` |
| ۱۸ | اعتبارسنجی سمت کاربر با `PageRemoteAttribute` | [جلسه ۱۸](18-page-remote-validation.md) | `Pages/Account/Register` |
| ۱۹ | استفاده از Anti-forgery Token در Razor Pages | [جلسه ۱۹](19-antiforgery.md) | `Pages/Errors/StatusCode.cshtml.cs`، `Pages/Account/Logout` |
| ۲۰ | CRUD عملی؛ پیکربندی پروژه و افزودن SQLite | [جلسه ۲۰](20-crud-setup-sqlite.md) | `Data/AppDbContext.cs`، `Data/DbInitializer.cs` |
| ۲۱ | پیاده‌سازی صفحات نمایش فهرست و جزئیات | [جلسه ۲۱](21-list-details-pages.md) | `Pages/Products/Index`، `Pages/Products/Details` |
| ۲۲ | مدیریت خطاها و رفتار مناسب برای درخواست‌های نامعتبر | [جلسه ۲۲](22-error-handling-invalid-requests.md) | `Pages/Errors/StatusCode`، `Program.cs` |
| ۲۳ | پیاده‌سازی جست‌وجو با Query String و Model Binding | [جلسه ۲۳](23-search-query-string.md) | `Pages/Products/Index` |
| ۲۴ | افزودن و ویرایش اطلاعات | [جلسه ۲۴](24-add-edit.md) | `Pages/Products/Create`، `Pages/Products/Edit` |
| ۲۵ | پیاده‌سازی فرایند حذف | [جلسه ۲۵](25-delete.md) | `Pages/Products/Delete` |
| ۲۶ | مدیریت درخواست‌های چندمرحله‌ای و چند Handler | [جلسه ۲۶](26-multistep-handlers.md) | `Pages/Requests/New` |
| ۲۷ | آشنایی با Page Filterها و چرخه حیات آن‌ها | [جلسه ۲۷](27-page-filters-lifecycle.md) | `Filters/PageLifecycleFilter.cs` |
| ۲۸ | پیاده‌سازی و استفاده از فیلترهای اختصاصی Razor Pages | [جلسه ۲۸](28-custom-filters.md) | `Filters/PageAuditFilter.cs`، `Filters/GlobalHeaderFilter.cs` |
| ۲۹ | تعیین دامنه اعمال Page Filterها و نحوه ثبت آن‌ها | [جلسه ۲۹](29-filter-scope-registration.md) | `Program.cs`، `Pages/FiltersDemo` |
| ۳۰ | آشنایی با Page Conventionها و پیکربندی متمرکز | [جلسه ۳۰](30-page-conventions.md) | `Program.cs` |
| ۳۱ | مدیریت دسترسی‌ها و محدودسازی صفحات و پوشه‌ها | [جلسه ۳۱](31-authorization.md) | `Program.cs`، `Pages/Account/`، `Areas/Admin/` |
| ۳۲ | مدیریت و سفارشی‌سازی پاسخ‌های 403 و 404 | [جلسه ۳۲](32-custom-403-404.md) | `Pages/Errors/StatusCode`، `Pages/Account/AccessDenied` |

## اجرای پروژه فصل اول
```bash
cd src/Chapter01.RazorPagesDemo
dotnet run
# http://localhost:5101
```
کاربران نمونه: `admin / Admin@123` (نقش Admin) و `user / User@123` (نقش User).

## نقشه صفحه‌های نمونه (برای آزمایش سریع)
- `/` صفحه اصلی و فهرست جلسات
- `/About` و `/about-us` (مسیر سفارشی)
- `/HandlersDemo`، `/ResultsDemo`، `/PartialsDemo`، `/ViewDataDemo`، `/Feedback/Create`
- `/Products` (CRUD با SQLite)، `/Requests/New` (فرم چندمرحله‌ای)، `/Requests` (نیازمند ورود)
- `/FiltersDemo`، `/Account/Register` (PageRemote)، `/Account/Login`، `/Admin` (فقط Admin)
- `/Help`، `/mvc/status` (Controller نمونه MVC)، `/Errors/StatusCode?code=404`

## نکات
- برای سادگی از `EnsureCreated()` به‌جای Migrations استفاده شده است؛ فایل `razorpagesdemo.db` در اولین اجرا ساخته می‌شود.
- صفحه خطای ۵۰۰ (`/Error`) در این پروژه دمو پیاده‌سازی نشده است.
