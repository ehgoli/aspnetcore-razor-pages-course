# جلسه ۱: معرفی دوره، تاریخچه و ماهیت Razor Pages

این اولین جلسه از دوره **آموزش Razor Pages در ASP.NET Core** است. در این جلسه ابتدا با هدف دوره، سرفصل‌ها، پیش‌نیازها و پروژه‌های عملی آشنا می‌شویم و بعد سراغ خود Razor Pages می‌رویم: از ریشه‌های تاریخی‌اش تا مفهوم، ساختار اولیه، سناریوهای کاربردی و مقایسه‌اش با MVC.

---

## 🎯 هدف از این دوره و چرا ساخته شد؟

هدف این دوره، آموزش **Razor Pages در ASP.NET Core** به زبان ساده و کاربردی است؛ طوری که بعد از پایان آن بتوانید یک وب‌اپلیکیشن واقعی بسازید و در پروژه‌های حرفه‌ای تصمیم بگیرید کجا از Razor Pages و کجا از MVC استفاده کنید.

### چرا این دوره ساخته شد؟

- **کمبود منابع فارسی کامل:** جدا از اینکه منابع فارسی همیشه سخت پیدا می‌شوند، همان‌ها هم اغلب بسیار ناقص‌اند.
- **دیدن کاربرد مفاهیم در عمل:** در خیلی از دوره‌ها شاید کاربرد مفاهیمی را که یاد می‌گیرید واقعاً درک نکنید و متوجه نشوید کجا باید از آن‌ها استفاده کنید؛ به همین دلیل در فصل دوم یک پروژه عملی در نظر گرفتیم.
- **زبان ساده و قابل‌فهم:** سعی کرده‌ایم مباحث را به ساده‌ترین زبان توضیح دهیم تا برای برنامه‌نویسان در هر سطحی قابل درک باشد.
- **به‌روز ماندن:** تلاش می‌کنیم همیشه دوره را به‌روز نگه داریم و قابلیت‌های جدید را پوشش دهیم.

### در پایان این دوره چه کارهایی می‌توانید انجام دهید؟

در پایان این دوره درک خیلی خوبی از Razor Pages خواهید داشت و می‌توانید از آن در پروژه‌های واقعی استفاده کنید. همچنین از همان ابتدا می‌توانید تشخیص دهید که Razor Pages برای پروژه شما انتخاب مناسبی است یا نه.

---

## 🗺️ سرفصل‌های کامل دوره

دوره شامل **۵۲ جلسه** در سه فصل است. هر جلسه یک فایل Markdown مستقل دارد؛ برای مطالعه هر جلسه روی عنوان آن کلیک کنید.

> با به‌روزرسانی دوره ممکن است سرفصل‌ها کمی تغییر کنند.

### فصل اول — مبانی Razor Pages (۳۲ جلسه)

| # | عنوان جلسه |
| --- | --- |
| ۱ | [معرفی دوره و بررسی تاریخچه Razor Pages](01-intro-history.md) |
| ۲ | [مقایسه معماری Razor Pages با MVC؛ مزایا و معایب](02-razor-pages-vs-mvc.md) |
| ۳ | [ایجاد اولین پروژه Razor Pages و بررسی ساختار آن](03-first-project.md) |
| ۴ | [فعال‌سازی Razor Pages در پروژه](04-enable-razor-pages.md) |
| ۵ | [درک عمیق Page Model و آشنایی با فایل `.cshtml.cs`](05-page-model.md) |
| ۶ | [چرخه حیات Razor Pages](06-lifecycle.md) |
| ۷ | [مسیریابی در Razor Pages و استفاده همزمان با MVC](07-routing-and-mvc.md) |
| ۸ | [ساخت مسیرهای سفارشی و پارامترهای ورودی صفحات](08-custom-routes-parameters.md) |
| ۹ | [آشنایی با Page Handler](09-page-handlers.md) |
| ۱۰ | [آشنایی با انواع خروجی‌ها و Resultها در ASP.NET Core](10-results.md) |
| ۱۱ | [کار با Layout، `_ViewStart.cshtml` و `_ViewImports.cshtml`](11-layout-viewstart-viewimports.md) |
| ۱۲ | [انتقال داده با ViewData و TempData](12-viewdata-tempdata.md) |
| ۱۳ | [Partial View، View Component و Tag Helper](13-partial-viewcomponent-taghelper.md) |
| ۱۴ | [ساختار پوشه‌ها و مسیریابی صفحات در Razor Pages](14-folder-structure-routing.md) |
| ۱۵ | [استفاده از Area در Razor Pages](15-areas.md) |
| ۱۶ | [Model Binding و نحوه دریافت و ارسال اطلاعات به صفحه](16-model-binding.md) |
| ۱۷ | [مدیریت ModelState و اعتبارسنجی مقادیر ورودی](17-modelstate-validation.md) |
| ۱۸ | [اعتبارسنجی سمت کاربر با `PageRemoteAttribute`](18-page-remote-validation.md) |
| ۱۹ | [استفاده از Anti-forgery Token در Razor Pages](19-antiforgery.md) |
| ۲۰ | [CRUD عملی؛ پیکربندی پروژه و افزودن SQLite](20-crud-setup-sqlite.md) |
| ۲۱ | [پیاده‌سازی صفحات نمایش فهرست و جزئیات](21-list-details-pages.md) |
| ۲۲ | [مدیریت خطاها و رفتار مناسب برای درخواست‌های نامعتبر](22-error-handling-invalid-requests.md) |
| ۲۳ | [پیاده‌سازی جست‌وجو با Query String و Model Binding](23-search-query-string.md) |
| ۲۴ | [افزودن و ویرایش اطلاعات](24-add-edit.md) |
| ۲۵ | [پیاده‌سازی فرایند حذف](25-delete.md) |
| ۲۶ | [مدیریت درخواست‌های چندمرحله‌ای و چند Handler](26-multistep-handlers.md) |
| ۲۷ | [آشنایی با Page Filterها و چرخه حیات آن‌ها](27-page-filters-lifecycle.md) |
| ۲۸ | [پیاده‌سازی و استفاده از فیلترهای اختصاصی Razor Pages](28-custom-filters.md) |
| ۲۹ | [تعیین دامنه اعمال Page Filterها و نحوه ثبت آن‌ها](29-filter-scope-registration.md) |
| ۳۰ | [آشنایی با Page Conventionها و پیکربندی متمرکز](30-page-conventions.md) |
| ۳۱ | [مدیریت دسترسی‌ها و محدودسازی صفحات و پوشه‌ها](31-authorization.md) |
| ۳۲ | [مدیریت و سفارشی‌سازی پاسخ‌های 403 و 404](32-custom-403-404.md) |

فهرست کامل فصل اول همراه با فایل‌های نمونه هر جلسه: [فصل اول](README.md)

### فصل دوم — پروژه عملی سیستم مدیریت تیکت (۱۲ جلسه)

| # | عنوان جلسه |
| --- | --- |
| ۱ | [معرفی پروژه و ساختار آن](../chapter-02/01-project-intro-structure.md) |
| ۲ | [مدل داده و EF Core با SQLite](../chapter-02/02-models-efcore-sqlite.md) |
| ۳ | [داشبورد و کلاس پایه `BasePageModel`](../chapter-02/03-dashboard.md) |
| ۴ | [احراز هویت، ورود و مدیریت نقش‌ها](../chapter-02/04-authentication-roles.md) |
| ۵ | [فهرست تیکت‌ها؛ فیلتر، صفحه‌بندی و کنترل دسترسی](../chapter-02/05-tickets-list-filter-pagination.md) |
| ۶ | [جست‌وجو با Query String و Model Binding](../chapter-02/06-search-query-string.md) |
| ۷ | [جزئیات تیکت، مکاتبات و چند Handler](../chapter-02/07-ticket-details-replies.md) |
| ۸ | [ثبت تیکت جدید با Input Model](../chapter-02/08-create-ticket-inputmodel.md) |
| ۹ | [ویرایش تیکت و کنترل مالکیت](../chapter-02/09-edit-ticket.md) |
| ۱۰ | [حذف تیکت و کنترل دسترسی مبتنی بر نقش](../chapter-02/10-delete-authorization.md) |
| ۱۱ | [مدیریت خطاها و صفحات سفارشی ۴۰۴ و ۴۰۳](../chapter-02/11-custom-error-pages.md) |
| ۱۲ | [Page Filter و Conventionهای متمرکز + جمع‌بندی فصل](../chapter-02/12-page-filter-conventions.md) |

فهرست کامل فصل دوم: [فصل دوم](../chapter-02/README.md)

### فصل سوم — Razor Class Library (۸ جلسه)

| # | عنوان جلسه |
| --- | --- |
| ۱ | [معرفی Razor Class Library و کاربردهای آن](../chapter-03/01-rcl-intro-use-cases.md) |
| ۲ | [ساخت RCL و ارجاع آن به پروژه اصلی](../chapter-03/02-create-rcl-project-reference.md) |
| ۳ | [انتقال و استفاده مجدد از Layout و Partial Viewها](../chapter-03/03-shared-layout-partials.md) |
| ۴ | [ارائه و استفاده از Razor Pageها از طریق کتابخانه](../chapter-03/04-rcl-pages-routing.md) |
| ۵ | [مدیریت فایل‌های Static در RCL](../chapter-03/05-static-files.md) |
| ۶ | [اولویت‌بندی و سفارشی‌سازی فایل‌های کتابخانه (Override)](../chapter-03/06-override-precedence.md) |
| ۷ | [سناریوهای کاربردی، محدودیت‌ها و نکات معماری RCL](../chapter-03/07-use-cases-limitations-architecture.md) |
| ۸ | [انتقال بخش‌های قابل‌استفاده‌مجدد فصل دوم به RCL + جمع‌بندی](../chapter-03/08-migrate-ch2-reusable-parts.md) |

فهرست کامل فصل سوم: [فصل سوم](../chapter-03/README.md)

---

## ✅ پیش‌نیازهای دوره

این دوره برای کسی نوشته شده است که **مبانی ASP.NET Core MVC را می‌داند** و می‌خواهد Razor Pages را یاد بگیرد. به همین دلیل مباحث عمومی MVC مثل Routing، Dependency Injection و Model Binding دوباره از صفر آموزش داده نمی‌شوند و تمرکز روی الگوی صفحه‌محور Razor Pages است.

| موضوع | سطح مورد نیاز | توضیح |
| --- | --- | --- |
| زبان C# | مقدماتی تا متوسط | کلاس، متد، `async/await` و `Task` |
| HTML و CSS | مقدماتی | ساختار صفحه و فرم‌های HTML |
| ASP.NET Core MVC | مقدماتی | Routing، Model Binding، Validation، Middleware و Dependency Injection |
| Entity Framework Core | مقدماتی | آشنایی با `DbContext` و LINQ؛ در جلسات CRUD و پروژه تیکت استفاده می‌شود |

### ابزارهای مورد نیاز

- **.NET SDK 10** (پروژه‌ها روی `net10.0` هدف‌گذاری شده‌اند)
- یک ویرایشگر کد مثل **Visual Studio Code** یا **Visual Studio**
- یک مرورگر وب برای تست صفحات

> **نکته:** اگر با مفاهیم پایه MVC آشنا نیستید، پیشنهاد می‌شود قبل از ادامه دوره، یک پروژه ساده MVC بسازید و Routing، Model Binding، Dependency Injection و EF Core را در حد یک CRUD ساده تمرین کنید.

---

## 🛠️ پروژه‌های عملی دوره

این دوره فقط تئوری نیست؛ سه پروژه عملی در پوشه `src/` قرار دارند که همگی در یک Solution واحد به نام `RazorPagesCourse.sln` جمع شده‌اند.

| پروژه | مسیر | پورت پیش‌فرض | نقش در دوره |
| --- | --- | --- | --- |
| دموی فصل اول | `src/Chapter01.RazorPagesDemo` | `5101` | نمونه قابل اجرا برای مفاهیم ۳۲ جلسه فصل اول |
| سیستم مدیریت تیکت | `src/Chapter02.TicketingSystem` | `5102` | پروژه واقعی با EF Core، احراز هویت، نقش‌ها و CRUD |
| کتابخانه RCL و پروژه میزبان | `src/Chapter03.RclDemo` | `5103` | انتقال بخش‌های مشترک رابط کاربری به کتابخانه |

### ۱) پروژه دموی فصل اول: `Chapter01.RazorPagesDemo`

قرار است سورس‌کدهای این پروژه را در اختیارتان بگذاریم تا بتوانید بهتر تمرین کنید. پروژه اصلی دوره در فصل دوم پیاده‌سازی می‌شود؛ اما اگر می‌خواهید یک خروجی از آن ببینید، وارد مسیر زیر شوید و اجرایش کنید:

```bash
cd src/Chapter01.RazorPagesDemo
dotnet run
# http://localhost:5101
```

همچنین برای اینکه در طول دوره درگیر دیتابیس و تنظیمات آن نشویم، برای سادگی کار از SQLite استفاده کردیم؛ SQLite نیازهای ما را در این دوره برطرف می‌کند.

### ۲) پروژه عملی فصل دوم: `Chapter02.TicketingSystem`

در این فصل یک **سیستم مدیریت تیکت** می‌سازیم. هدف اصلی ساختن یک پروژه کاملاً آماده و بی‌نقص نیست؛ بلکه می‌خواهیم ببینیم مطالبی را که در فصل اول یاد گرفته‌ایم چگونه در دنیای واقعی به کار می‌روند:

- داشبورد با آمار تیکت‌ها بر اساس نقش کاربر
- فهرست تیکت‌ها با فیلتر، جست‌وجو و صفحه‌بندی
- ثبت، ویرایش و حذف تیکت با کنترل دسترسی
- جزئیات تیکت همراه با مکاتبات، پاسخ‌دهی، یادداشت داخلی و تغییر وضعیت
- سه نقش **Admin** (مدیر)، **Agent** (کارشناس) و **User** (کاربر عادی)
- فیلتر `TicketActivityFilter` و Conventionهای متمرکز
- صفحات خطای سفارشی برای کدهای ۴۰۳، ۴۰۴ و سایر وضعیت‌ها

```bash
cd src/Chapter02.TicketingSystem
dotnet run
# http://localhost:5102
```

| نام کاربری | رمز عبور | نقش |
| --- | --- | --- |
| `admin` | `Admin@123` | Admin |
| `agent` | `Agent@123` | Agent |
| `user` | `User@123` | User |
| `reza` | `Reza@123` | User |

### ۳) پروژه فصل سوم: `Chapter03.RclDemo`

این فصل دو پروژه دارد:

- **`TicketingSystem.Rcl`**: کتابخانه RCL شامل Layout مشترک، Partialهای `_Toast` و `_ValidationScriptsPartial`، صفحات `Help/Index` و `Help/Faq` و فایل‌های `library.css` و `library.js`
- **`TicketingSystem.Web`**: پروژه میزبان که به RCL ارجاع می‌دهد و صفحه `/Help` را Override می‌کند، در حالی که `/Help/Faq` و فایل‌های Static هنوز از کتابخانه سرو می‌شوند

```bash
cd src/Chapter03.RclDemo/TicketingSystem.Web
dotnet run
# http://localhost:5103
```

کاربران نمونه همان کاربران فصل دوم هستند.

### ساخت کل Solution و نکات اجرا

```bash
cd src
dotnet build RazorPagesCourse.sln
```

- در پروژه‌های فصل دوم و سوم، دیتابیس SQLite (`ticketing.db`) در اولین اجرا ساخته و با داده‌های نمونه پر می‌شود. برای شروع مجدد، فایل‌های `ticketing.db*` را حذف کنید.
- برای سادگی آموزشی از `EnsureCreated()` و `Seed()` استفاده شده است؛ در پروژه واقعی از EF Core Migrations استفاده کنید.
- کاربران و رمزهای نمونه فقط برای آموزش هستند؛ در پروژه واقعی از ASP.NET Core Identity استفاده کنید.

---

## 📜 تاریخچه: Razor Pages از کجا آمد؟

برای فهمیدن اینکه چرا Razor Pages وجود دارد، باید مسیر تکامل آن را از دسکتاپ تا وب دنبال کنیم.

### ۱) WinForms: ریشه ایده «صفحه + رویداد + Code-Behind»

در اوایل دهه ۲۰۰۰، **Windows Forms (WinForms)** روش اصلی ساخت برنامه‌های دسکتاپ در .NET بود. در WinForms برنامه‌نویس یک فرم می‌ساخت، کنترل‌هایی مثل دکمه و TextBox را روی آن می‌گذاشت و برای هر رویداد (مثل کلیک دکمه) کد می‌نوشت:

```csharp
private void btnSave_Click(object sender, EventArgs e)
{
    // Save the form data
}
```

ویژگی‌های اصلی WinForms:

- طراحی بصری با Drag & Drop
- برنامه‌نویسی رویدادمحور (Event-Driven)
- کنترل‌های آماده مثل دکمه، جدول و TextBox
- کد پشت فرم (Code-Behind)

### ۲) ASP.NET Web Forms: همان ایده در دنیای وب

وقتی مایکروسافت می‌خواست توسعه‌دهندگان دسکتاپ را به سمت وب بیاورد، **ASP.NET Web Forms** را معرفی کرد (حدود سال ۲۰۰۲، همراه با .NET Framework 1.0). ایده اصلی Web Forms از **WinForms** گرفته شد: برنامه‌نویس همچنان با فرم، کنترل‌ها و رویدادها کار می‌کرد و وب‌سایت حس یک برنامه دسکتاپ را داشت.

Web Forms مفاهیم و اصطلاحات خاص خودش را داشت:

- هر صفحه دو فایل داشت: `Default.aspx` برای ظاهر و کنترل‌ها و `Default.aspx.cs` برای کد پشت صفحه (Code-Behind) مثل `Page_Load` و `Button_Click`
- **Server Controls:** کنترل‌های آماده سروری مثل دکمه، جدول و TextBox
- **PostBack:** ارسال دوباره صفحه به سرور بعد از یک رویداد؛ مثلاً کلیک روی دکمه
- **ViewState:** وضعیت کنترل‌ها و صفحه بین درخواست‌ها نگه داشته می‌شد
- **Master Page:** قالبی مشترک برای سربرگ، منو و پاورقی که چند صفحه از آن استفاده می‌کردند

Web Forms برای ساخت سریع فرم‌های اداری و داخلی محبوب بود، اما ضعف‌هایی هم داشت:

- تولید HTML پیچیده و سخت برای کنترل کامل
- `ViewState` سنگین که حجم صفحه را زیاد می‌کرد
- چرخه حیات پیچیده صفحه
- تست دشوار کد پشت صفحه
- وابستگی زیاد به کنترل‌های سرور

> **نکته تاریخی:** Web Forms در ASP.NET قدیمی اجرا می‌شود و با ASP.NET Core یکی نیست. آنچه در Razor Pages ادامه پیدا کرد، **الگوی ذهنی صفحه‌محور** است، نه خود Web Forms.

### ۳) ASP.NET MVC و موتور Razor

در سال ۲۰۰۹ **ASP.NET MVC** معرفی شد تا مشکلات Web Forms را حل کند. در MVC برای هر صفحه سه بخش داشتیم:

- **Controller:** دریافت درخواست و تصمیم‌گیری
- **Action:** آماده‌سازی داده
- **View:** تولید HTML

MVC کنترل کامل روی HTML، URL و تست را می‌داد؛ اما برای یک صفحه ساده مثل «درباره ما» یا «تماس با ما» هنوز باید Controller، Action و View جداگانه می‌ساختیم. این کد اضافی برای صفحات ساده خسته‌کننده بود.

#### موتور Razor چیست؟

حدود سال‌های ۲۰۱۰–۲۰۱۱ موتور قالب‌بندی **Razor** در MVC 3 معرفی شد. Razor یک موتور قالب‌بندی (Template Engine) است که به شما اجازه می‌دهد HTML و کد C# را در یک فایل `.cshtml` کنار هم بنویسید.

نحوه کار Razor ساده است: هر جا با علامت `@` روبه‌رو شوید، یعنی از حالت HTML وارد کد C# شده‌اید. با `@` می‌توانید یک مقدار را چاپ کنید، شرط بنویسید، حلقه بزنید یا یک بلوک کد تعریف کنید:

```cshtml
@{
    var userName = "احسان";
}

<h1>سلام @userName</h1>

@if (DateTime.Now.Hour < 12)
{
    <p>صبح بخیر!</p>
}
```

Razor قالب‌ها را به کد C# کامپایل می‌کند؛ به همین دلیل خروجی سریع است و خطاهای کد در زمان ساخت قابل تشخیص‌اند. همچنین Razor به‌صورت پیش‌فرض خروجی را HTML-Encode می‌کند تا امنیت صفحه‌ها در برابر تزریق اسکریپت بیشتر شود. Layoutها، Partial Viewها و Tag Helperها هم بر پایه همین موتور کار می‌کنند. Razor هم در Viewهای MVC استفاده می‌شود و هم در Razor Pages؛ بنابراین Razor Pages نامش را از همین موتور گرفته است.

### ۴) ASP.NET Core و تولد Razor Pages (۲۰۱۷)

**ASP.NET Core** در سال ۲۰۱۶ به‌عنوان نسخه cross platform (چند سکویی)، سبک و مدرن ASP.NET معرفی شد. سپس تیم ASP.NET Core به این نتیجه رسید که می‌توان **راحتی صفحه‌محور Web Forms** را با **قدرت و تمیزی ASP.NET Core MVC** ترکیب کرد.

نتیجه، **Razor Pages** بود که همراه با **ASP.NET Core 2.0** در سال ۲۰۱۷ معرفی شد.

> **نکته مهم برای جلوگیری از سوءتفاهم:**
>
> Razor Pages از نظر فناوری **روی Razor و زیرساخت ASP.NET Core MVC ساخته شده است** و کد Web Forms را اجرا نمی‌کند. اما از نظر الگوی ذهنی و تجربه توسعه، **از Web Forms الهام گرفته است**: «هر صفحه یک واحد مستقل با ظاهر و منطق خودش است.»

### شباهت‌ها و تفاوت‌های Web Forms و Razor Pages

| ASP.NET Web Forms | Razor Pages | توضیح |
| --- | --- | --- |
| `Page.aspx` + `Page.aspx.cs` | `Page.cshtml` + `Page.cshtml.cs` | ظاهر و منطق کنار هم |
| `Page_Load` | `OnGet` | اجرای اولیه هنگام باز شدن صفحه |
| `Button_Click` و PostBack | `OnPost` و Page Handler | پاسخ به ارسال فرم |
| ViewState و کنترل‌های سرور | HTML استاندارد و Tag Helper | خروجی سبک‌تر و قابل‌کنترل |
| چرخه حیات پیچیده | چرخه ساده و قابل‌پیش‌بینی | یادگیری و تست راحت‌تر |

### خط زمانی کوتاه

| زمان | اتفاق مهم |
| --- | --- |
| حدود ۲۰۰۲ | WinForms و ASP.NET Web Forms در .NET Framework 1.0 |
| ۲۰۰۹ | ASP.NET MVC 1.0 |
| ۲۰۱۰–۲۰۱۱ | موتور Razor در MVC 3 |
| ۲۰۱۶ | ASP.NET Core 1.0 |
| **۲۰۱۷ — ASP.NET Core 2.0** | **معرفی Razor Pages** |
| نسخه‌های بعدی ASP.NET Core | بهبود Handlerها، Filterها، Conventionها و مسیریابی |
| امروز | قالب `dotnet new webapp` به‌صورت پیش‌فرض پروژه Razor Pages می‌سازد |

---

## 🧩 Razor Pages چیست؟ و ساختار اولیه آن چگونه است؟

**Razor Pages یک مدل برنامه‌نویسی صفحه‌محور (Page-Focused) در ASP.NET Core است.** در این مدل به‌جای اینکه ابتدا Controller بسازیم و بعد به View برسیم، **خود صفحه نقطه ورود درخواست است**: صفحه درخواست مرورگر را دریافت می‌کند، منطق موردنیاز را اجرا می‌کند و خروجی HTML را برمی‌گرداند. هر صفحه در Razor Pages از دو بخش اصلی تشکیل شده است: یک **Razor View** برای ظاهر صفحه و یک **Page Model** برای منطق صفحه؛ هر دو کنار هم و داخل پوشه `Pages` قرار می‌گیرند. Razor Pages بخشی از ASP.NET Core است و از همان امکانات MVC مثل Dependency Injection، Model Binding و Filterها استفاده می‌کند.

### ساختار سلوشن Razor Pages

یک سلوشن ساده Razor Pages ساختاری شبیه این دارد:

```text
MyRazorApp.sln
└── MyRazorApp/
    ├── Pages/
    │   ├── Index.cshtml
    │   ├── Index.cshtml.cs
    │   ├── About.cshtml
    │   ├── About.cshtml.cs
    │   ├── Shared/
    │   │   └── _Layout.cshtml
    │   ├── _ViewImports.cshtml
    │   └── _ViewStart.cshtml
    ├── wwwroot/
    │   ├── css/
    │   ├── js/
    │   └── lib/
    ├── appsettings.json
    └── Program.cs
```

### ۱) هر صفحه معمولاً یک جفت فایل دارد

| فایل | نقش |
| --- | --- |
| `Pages/About.cshtml` | **Razor View**: ظاهر صفحه (HTML و کد Razor) |
| `Pages/About.cshtml.cs` | **Page Model**: منطق صفحه (کلاس `AboutModel` با Handlerها) |

یک Razor View و یک Page Model با هم یک صفحه را می‌سازند. Razor View فقط ظاهر و HTML صفحه را تعریف می‌کند و Page Model داده‌های موردنیاز، اعتبارسنجی و منطق پردازش درخواست را در اختیار آن می‌گذارد. همه صفحات و فایل‌های Shared در پوشه `Pages` قرار می‌گیرند؛ این پوشه یک قرارداد انحصاری و تعریف‌شده در ASP.NET است.

مثال ساده صفحه «درباره ما»:

```cshtml
@page
@model AboutModel
<h2>@ViewData["Title"]</h2>
<p>@Model.Message</p>
```

```csharp
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MyApp.Pages;

public class AboutModel : PageModel
{
    public string Message { get; private set; } = "خوش آمدید!";

    public void OnGet()
    {
    }
}
```

> **مقایسه با MVC:** در MVC، View وظیفه نمایش را دارد و Controller منطق درخواست را مدیریت می‌کند. در Razor Pages همین دو نقش را Razor View و Page Model بازی می‌کنند؛ با این تفاوت که Page Model به همان صفحه گره خورده و کنار فایل View قرار دارد. همین موضوع درک و پیدا کردن کد هر صفحه را ساده‌تر می‌کند.

### ۲) منطق صفحه با Handlerها اجرا می‌شود

متدهای `PageModel` بر اساس نوع درخواست HTTP نام‌گذاری می‌شوند:

| متد | زمان اجرا |
| --- | --- |
| `OnGet()` | باز شدن صفحه با درخواست GET |
| `OnPost()` | ارسال فرم با درخواست POST |
| `OnPostDeleteAsync()` | کلیک روی دکمه‌ای با `asp-page-handler="Delete"` |
| `OnPostReplyAsync()` | کلیک روی دکمه‌ای با `asp-page-handler="Reply"` |

حتی اگر یک صفحه چند دکمه مختلف داشته باشد، همه منطق آن در همان `PageModel` کنار هم می‌ماند.

### ۳) مسیر صفحه از محل فایل مشخص می‌شود

مسیریابی در این مدل خیلی ساده‌تر از چیزی است که تصور می‌کنید! نام هر صفحه دقیقاً آدرس همان صفحه است؛ اگر صفحه‌ای داخل یک پوشه در `Pages` باشد، نام پوشه هم به آدرس اضافه می‌شود:

| فایل | آدرس |
| --- | --- |
| `Pages/Index.cshtml` | `/` یا `/Index` |
| `Pages/About.cshtml` | `/About` |
| `Pages/Feedback/Create.cshtml` | `/Feedback/Create` |
| `Pages/Tickets/Index.cshtml` | `/Tickets` |

در جلسه ۸ می‌بینیم که می‌توان مسیر سفارشی هم تعریف کرد.

### ۴) فعال‌سازی و استفاده از این مدل در ASP.NET

برای استفاده از Razor Pages در ASP.NET Core باید دو کار انجام دهیم:

1. سرویس‌های Razor Pages را با `AddRazorPages()` به برنامه اضافه کنیم.
2. مسیرهای Razor Pages را با `MapRazorPages()` به سیستم مسیریابی معرفی کنیم.

در ساده‌ترین حالت، فایل `Program.cs` به این شکل است:

```csharp
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

var app = builder.Build();

app.MapRazorPages();

app.Run();
```

### ۵) Razor Pages تکنولوژی جداگانه نیست

Razor Pages یک تکنولوژی متفاوت از ASP.NET در .NET نیست؛ بلکه یک **programming model** در همان فریمورک ASP.NET است، درست مثل MVC. نکته این است که این الگوها در زبان‌ها و فریمورک‌های دیگر مثل PHP، Go، JavaScript و ... هم دیده می‌شوند؛ مخصوصاً الگوی MVC.

همچنین خیلی از قابلیت‌ها و تنظیمات عمومی بین این دو مدل برنامه‌نویسی مشترک است؛ مثل:

- Dependency Injection
- Model Binding و Validation
- Layout، Partial View و View Component
- Tag Helpers
- احراز هویت و EF و سایر سرویس‌ها

---

## 🚀 سناریوهایی که Razor Pages در آن‌ها خیلی کارآمد است

Razor Pages برای سناریوهای **صفحه‌محور** بسیار مناسب است؛ یعنی جاهایی که کاربر با یک صفحه، فرم و چند دکمه سر و کار دارد و می‌خواهید ظاهر و منطق هر صفحه کنار هم و خوانا باشد. اگر بخش زیادی از پروژه شما از جنس صفحه و فرم است، Razor Pages انتخاب بسیار کارآمدی خواهد بود.

| سناریو | چرا Razor Pages مناسب است؟ | نمونه در این دوره |
| --- | --- | --- |
| صفحات محتوایی و عمومی | صفحه، فرم ساده و بدون نیاز به Controller جداگانه | صفحه اصلی، درباره ما و تماس با ما |
| فرم‌ها و عملیات CRUD | الگوی `OnGet` برای نمایش فرم و `OnPost` برای ذخیره، طبیعی و خوانا است | مدیریت محصولات و ثبت تیکت |
| صفحات چنددکمه‌ای | چند Handler در یک `PageModel` کنار هم قرار می‌گیرند | صفحه جزئیات تیکت با Reply، ChangeStatus و Assign |
| پنل‌ها و داشبوردها | دسترسی کل پوشه با Convention قابل تنظیم است | محدودسازی `/Tickets` یا `/Account` |
| ورود و ثبت‌نام | فرم‌های استاندارد و اعتبارسنجی سمت سرور | صفحات `Account/Login` و `Account/Register` |
| مهاجرت از Web Forms | ذهنیت صفحه‌محور و جفت فایل ظاهر/منطق آشناست | پروژه‌های قدیمی فرم‌محور |
| تیم‌های کوچک و پروژه‌های آموزشی | پیدا کردن کد هر صفحه، Code Review و یادگیری ساده‌تر است | همین دوره |

### کجا Razor Pages گزینه اول نیست؟

- وقتی فقط **API خالص JSON** برای موبایل، SPA یا سرویس‌های دیگر می‌نویسید؛ در این حالت **MVC Controller یا Minimal API** طبیعی‌تر است.
- وقتی یک Action واحد بسته به شرایط باید **چند View کاملاً متفاوت** برگرداند.
- وقتی کل پروژه بر محور **Endpointهای RESTful و منطق سرویس** سازمان‌دهی شده است.

---

## ⚖️ مقایسه Razor Pages با MVC در سناریوهای مختلف

**Razor Pages و MVC رقیب یکدیگر نیستند.** Razor Pages روی همان زیرساخت ASP.NET Core MVC ساخته شده و هر دو در یک پروژه قابل استفاده همزمان هستند. تفاوت اصلی در **محل قرارگیری کد و نحوه مسیریابی** است.

### یک صفحه در MVC و Razor Pages

صفحه «تماس با ما» در MVC:

```text
Controllers/HomeController.cs   →  public IActionResult Contact() { ... }
Views/Home/Contact.cshtml       →  ظاهر صفحه
```

همان صفحه در Razor Pages:

```text
Pages/Contact.cshtml            →  ظاهر صفحه
Pages/Contact.cshtml.cs         →  ContactModel.OnGet() / OnPost()
```

### مقایسه فنی

| وجه مقایسه | ASP.NET Core MVC | Razor Pages |
| --- | --- | --- |
| واحد اصلی | Controller + Action + View | صفحه: `.cshtml` + `.cshtml.cs` |
| مسیریابی | بر اساس Route، نام Controller و Action | بر اساس مسیر فایل در پوشه `Pages` |
| محل منطق | داخل Controller (ممکن است دور از View باشد) | داخل `PageModel` همان صفحه |
| چند عمل روی یک صفحه | چند Action در Controller | چند Handler در همان `PageModel` |
| صفحات ساده و فرم‌محور | نیاز به کد اضافی Controller/Action | فقط دو فایل کنار هم، بدون Controller |
| API خالص JSON | بسیار مناسب | معمولاً گزینه اول نیست |
| امکانات ASP.NET Core | DI، Binding، Validation، Filter، Auth | دقیقاً همان امکانات |
| یادگیری اولیه | نیاز به درک کامل Routing MVC | صفحه‌محور و ساده‌تر |
| استفاده همزمان در یک پروژه | بله | بله |

### کدام را در چه سناریویی انتخاب کنیم؟

| سناریو | انتخاب پیشنهادی | دلیل |
| --- | --- | --- |
| صفحه محتوایی یا فرم ساده | **Razor Pages** | بدون Controller و Action اضافی |
| CRUD و فرم‌های چندمرحله‌ای | **Razor Pages** | منطق هر صفحه کنار ظاهر آن است |
| صفحه با چند دکمه و چند Handler | **Razor Pages** | همه Handlerها در یک `PageModel` |
| پنل مدیریت با محدودیت پوشه‌ای | **Razor Pages** | Conventionهای مجوزدهی روی پوشه‌ها |
| API خالص JSON برای موبایل یا SPA | **MVC Controller یا Minimal API** | تمرکز روی Endpoint و داده JSON |
| یک Action با چند View کاملاً متفاوت | **MVC Controller** | آزادی بیشتر در انتخاب View |
| سرویس‌های RESTful و منطق تجاری | **MVC Controller یا Minimal API** | ساختار مناسب برای Endpointها |

### استفاده همزمان Razor Pages و MVC

می‌توانید در یک پروژه هم صفحات Razor Pages و هم Controllerهای MVC داشته باشید. کافی است سرویس‌ها و مسیرهای هر دو را ثبت کنید:

```csharp
builder.Services.AddRazorPages();
builder.Services.AddControllersWithViews();

var app = builder.Build();

app.MapControllerRoute(
    name: "mvc",
    pattern: "mvc/{controller=Status}/{action=Index}/{id?}");

app.MapRazorPages();
```

در خیلی از پروژه‌ها برای تمیز نگه داشتن کد از هر دو الگو همزمان استفاده می‌کنند؛ برای مثال پنل‌های ادمین را با Razor Pages می‌سازند و سایر بخش‌های سایت را با MVC پیاده‌سازی می‌کنند.

### قانون ساده تصمیم‌گیری

> - اگر محور کار **صفحه و فرم** است → **Razor Pages**
> - اگر محور کار **Endpoint و داده JSON** است → **MVC Controller یا Minimal API**
> - اگر هر دو لازم است → **هر دو را در یک پروژه استفاده کنید**

---

## 📂 فایل‌ها و مستندات مرتبط

- [سرفصل دوره (Document.pdf)](../../Document.pdf)
- [راهنمای کلی دوره (README)](../../README.md)
- [Program.cs پروژه دمو: ثبت `AddRazorPages()` و `MapRazorPages()`](../../src/Chapter01.RazorPagesDemo/Program.cs)
- [فصل سوم، جلسه ۱: معرفی RCL و کاربردهای آن](../chapter-03/01-rcl-intro-use-cases.md)

---

## 📚 منابع و رفرنس‌ها

همیشه بهترین مرجع برای یادگیری هر چیزی، مستنداتی است که خود سازنده آن را نوشته است. درباره Razor Pages که تکنولوژی نسبتاً جدیدی هم هست، **Microsoft Learn** می‌تواند خیلی به دردتان بخورد. منابع رسمی زیر برای مطالعه بیشتر پیشنهاد می‌شوند:

1. [Razor Pages in ASP.NET Core — Microsoft Learn](https://learn.microsoft.com/aspnet/core/razor-pages/)
2. [Get started with Razor Pages in ASP.NET Core — Microsoft Learn](https://learn.microsoft.com/aspnet/core/tutorials/razor-pages/razor-pages-start)
3. [Razor Pages filters — Microsoft Learn](https://learn.microsoft.com/aspnet/core/razor-pages/filter)
4. [Razor Pages route and app conventions — Microsoft Learn](https://learn.microsoft.com/aspnet/core/razor-pages/razor-pages-conventions)
5. [Razor Pages authorization conventions — Microsoft Learn](https://learn.microsoft.com/aspnet/core/security/authorization/razor-pages-authorization)
6. [Create reusable UI using the Razor class library (RCL) — Microsoft Learn](https://learn.microsoft.com/aspnet/core/razor-pages/ui-class)
7. [ASP.NET Core MVC overview — Microsoft Learn](https://learn.microsoft.com/aspnet/core/mvc/overview)
8. [Razor syntax reference for ASP.NET Core — Microsoft Learn](https://learn.microsoft.com/aspnet/core/mvc/views/razor)
9. [ASP.NET Web Forms documentation — Microsoft Learn](https://learn.microsoft.com/aspnet/web-forms/)
10. [Windows Forms documentation — Microsoft Learn](https://learn.microsoft.com/dotnet/desktop/winforms/)
11. [Announcing ASP.NET Core 2.0 — .NET Blog](https://devblogs.microsoft.com/dotnet/announcing-asp-net-core-2-0/)
12. [Download .NET 10 — Microsoft](https://dotnet.microsoft.com/download/dotnet/10.0)
13. [Entity Framework Core documentation — Microsoft Learn](https://learn.microsoft.com/ef/core/)
14. [SQLite Documentation](https://www.sqlite.org/docs.html)
