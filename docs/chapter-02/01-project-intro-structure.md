# جلسه ۱: معرفی پروژه سیستم تیکت و ساختار آن

## 🎯 هدف این جلسه
- آشنایی با پروژه عملی فصل دوم: **سیستم مدیریت تیکت (Ticketing System)**
- مرور امکانات پروژه و ساختار پوشه‌ها
- اجرای پروژه و آشنایی با کاربران نمونه

## 📚 درباره پروژه
در فصل اول یاد گرفتیم Razor Pages چطور کار می‌کند. در این فصل همه آن مفاهیم را در یک پروژه واقعی به کار می‌بریم: سامانه‌ای که کاربران در آن **تیکت پشتیبانی** ثبت می‌کنند، کارشناسان به آن‌ها پاسخ می‌دهند، وضعیت تیکت‌ها تغییر می‌کند و مدیر سیستم کنترل کامل دارد.

### امکانات پروژه
- ✅ ورود کاربران با **سه نقش**: مدیر (`Admin`)، کارشناس (`Agent`) و کاربر عادی (`User`)
- ✅ داشبورد با آمار تیکت‌ها (بر اساس نقش کاربر)
- ✅ فهرست تیکت‌ها با **جست‌وجو، فیلتر وضعیت/اولویت و صفحه‌بندی**
- ✅ صفحه جزئیات تیکت با **مکاتبات** و امکان ثبت پاسخ
- ✅ **یادداشت داخلی** برای کارشناسان (کاربر عادی آن را نمی‌بیند)
- ✅ ثبت، ویرایش و حذف تیکت (با کنترل دسترسی دقیق)
- ✅ **Page Filter** برای ثبت لاگ فعالیت روی صفحات تیکت (از طریق Convention)
- ✅ صفحات خطای سفارشی برای کدهای ۴۰۴، ۴۰۳ و ...

## 🗂️ ساختار پوشه‌های پروژه
```
Chapter02.TicketingSystem/
├── Data/
│   ├── AppDbContext.cs          ← DbContext پروژه
│   └── DbInitializer.cs         ← داده‌های نمونه اولیه
├── Filters/
│   └── TicketActivityFilter.cs  ← فیلتر ثبت فعالیت (جلسه ۱۲)
├── InputModels/
│   ├── LoginInputModel.cs       ← مدل فرم ورود
│   ├── ReplyInputModel.cs       ← مدل فرم پاسخ
│   └── TicketInputModel.cs      ← مدل فرم ثبت/ویرایش تیکت
├── Models/
│   └── TicketModels.cs          ← Ticket، TicketReply و Enumها
├── Pages/
│   ├── BasePageModel.cs         ← کلاس پایه برای دسترسی به اطلاعات کاربر
│   ├── Index.cshtml(.cs)        ← داشبورد
│   ├── Account/                 ← Login، Logout، AccessDenied
│   ├── Errors/StatusCode        ← صفحه یکپارچه خطاها
│   ├── Shared/                  ← _Layout و Partialهای Badge
│   └── Tickets/                 ← Index، Details، Create، Edit، Delete
├── Services/
│   └── DemoUserStore.cs         ← کاربران نمونه
├── wwwroot/                     ← فایل‌های استاتیک
├── appsettings.json             ← Connection String
├── Program.cs                   ← پیکربندی برنامه
└── TicketingSystem.csproj       ← فایل پروژه
```

## ▶️ اجرای پروژه
```bash
cd src/Chapter02.TicketingSystem
dotnet run
```
سپس آدرس `http://localhost:5102` را در مرورگر باز کنید. در اولین اجرا فایل دیتابیس `ticketing.db` (SQLite) به‌صورت خودکار ساخته و با ۶ تیکت نمونه پر می‌شود.

## 👤 کاربران نمونه
| نام کاربری | رمز عبور | نقش | نام نمایشی |
|---|---|---|---|
| `admin` | `Admin@123` | Admin (مدیر) | مدیر سیستم |
| `agent` | `Agent@123` | Agent (کارشناس) | کارشناس پشتیبانی |
| `user` | `User@123` | User (کاربر) | سارا محمدی |
| `reza` | `Reza@123` | User (کاربر) | رضا احمدی |

> ⚠️ این کاربران فقط برای آموزش و سادگی در حافظه ذخیره شده‌اند. در پروژه واقعی از **ASP.NET Core Identity** استفاده کنید.

## 📂 فایل‌های این جلسه
- [TicketingSystem.csproj](../../src/Chapter02.TicketingSystem/TicketingSystem.csproj)
- [Program.cs](../../src/Chapter02.TicketingSystem/Program.cs)
- [Services/DemoUserStore.cs](../../src/Chapter02.TicketingSystem/Services/DemoUserStore.cs)
- [Pages/Index.cshtml](../../src/Chapter02.TicketingSystem/Pages/Index.cshtml)

## ✅ خلاصه
- فصل دوم یک پروژه کامل سیستم تیکت است که مفاهیم فصل اول را در عمل جمع می‌کند.
- پروژه سه نقش دارد: مدیر، کارشناس و کاربر عادی.
- همه بخش‌ها در پوشه‌های مشخص (`Tickets`، `Account`، `Errors` و ...) سازمان‌دهی شده‌اند.
