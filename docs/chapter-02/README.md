# فصل دوم: پروژه عملی سیستم مدیریت تیکت (۱۲ جلسه)

در این فصل آموخته‌های فصل اول را در قالب یک پروژه واقعی **سیستم مدیریت تیکت (Ticketing System)** به کار می‌بریم. پروژه در `src/Chapter02.TicketingSystem` قرار دارد.

## فهرست جلسات

| # | عنوان | سند | فایل‌های کلیدی |
|---|---|---|---|
| ۱ | معرفی پروژه و ساختار آن | [جلسه ۱](01-project-intro-structure.md) | `Program.cs`، `Services/DemoUserStore.cs` |
| ۲ | مدل داده و EF Core با SQLite | [جلسه ۲](02-models-efcore-sqlite.md) | `Models/TicketModels.cs`، `Data/AppDbContext.cs`، `Data/DbInitializer.cs` |
| ۳ | داشبورد و کلاس پایه `BasePageModel` | [جلسه ۳](03-dashboard.md) | `Pages/Index`، `Pages/BasePageModel.cs` |
| ۴ | احراز هویت، ورود و مدیریت نقش‌ها | [جلسه ۴](04-authentication-roles.md) | `Pages/Account/Login`، `Pages/Account/Logout`، `Program.cs` |
| ۵ | فهرست تیکت‌ها؛ فیلتر، صفحه‌بندی و کنترل دسترسی | [جلسه ۵](05-tickets-list-filter-pagination.md) | `Pages/Tickets/Index` |
| ۶ | جست‌وجو با Query String و Model Binding | [جلسه ۶](06-search-query-string.md) | `Pages/Tickets/Index.cshtml.cs` |
| ۷ | جزئیات تیکت، مکاتبات و چند Handler | [جلسه ۷](07-ticket-details-replies.md) | `Pages/Tickets/Details`، `InputModels/ReplyInputModel.cs` |
| ۸ | ثبت تیکت جدید با Input Model | [جلسه ۸](08-create-ticket-inputmodel.md) | `Pages/Tickets/Create`، `InputModels/TicketInputModel.cs` |
| ۹ | ویرایش تیکت و کنترل مالکیت | [جلسه ۹](09-edit-ticket.md) | `Pages/Tickets/Edit` |
| ۱۰ | حذف تیکت و کنترل دسترسی مبتنی بر نقش | [جلسه ۱۰](10-delete-authorization.md) | `Pages/Tickets/Delete` |
| ۱۱ | مدیریت خطاها و صفحات سفارشی ۴۰۴ و ۴۰۳ | [جلسه ۱۱](11-custom-error-pages.md) | `Pages/Errors/StatusCode`، `Pages/Account/AccessDenied` |
| ۱۲ | Page Filter و Conventionهای متمرکز + جمع‌بندی فصل | [جلسه ۱۲](12-page-filter-conventions.md) | `Filters/TicketActivityFilter.cs`، `Program.cs` |

## امکانات پروژه
- ورود با سه نقش: **Admin** (مدیر)، **Agent** (کارشناس)، **User** (کاربر عادی)
- داشبورد با آمار تیکت‌ها بر اساس نقش کاربر
- فهرست تیکت‌ها با جست‌وجو، فیلتر وضعیت/اولویت و صفحه‌بندی
- جزئیات تیکت با مکاتبات، پاسخ‌دهی، یادداشت داخلی (فقط کارشناس/مدیر) و تغییر وضعیت/ارجاع
- ثبت، ویرایش و حذف (فقط مدیر) تیکت با Input Model و کنترل دسترسی
- فیلتر `TicketActivityFilter` روی همه صفحات `/Tickets` از طریق Convention
- صفحه خطای یکپارچه برای ۴۰۴، ۴۰۳، ۴۰۰ و ...

## اجرای پروژه
```bash
cd src/Chapter02.TicketingSystem
dotnet run
# http://localhost:5102
```

### کاربران نمونه (فقط برای آموزش)
| نام کاربری | رمز عبور | نقش | نام نمایشی |
|---|---|---|---|
| `admin` | `Admin@123` | Admin | مدیر سیستم |
| `agent` | `Agent@123` | Agent | کارشناس پشتیبانی |
| `user` | `User@123` | User | سارا محمدی |
| `reza` | `Reza@123` | User | رضا احمدی |

## نکات
- دیتابیس SQLite (`ticketing.db`) در اولین اجرا با `EnsureCreated()` ساخته و با ۶ تیکت نمونه پر می‌شود. برای شروع مجدد، فایل `ticketing.db*` را حذف کنید.
- ذخیره کاربران و رمزها در `DemoUserStore` ساده است و فقط جنبه آموزشی دارد؛ در پروژه واقعی از ASP.NET Core Identity استفاده کنید.
- صفحه خطای ۵۰۰ (`/Error`) در این پروژه دمو پیاده‌سازی نشده است.
