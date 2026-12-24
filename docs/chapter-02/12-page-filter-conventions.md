# جلسه ۱۲: Page Filter و Conventionهای متمرکز در پروژه تیکت

## 🎯 هدف این جلسه
- ساخت یک Page Filter برای ثبت لاگ فعالیت کاربران روی صفحات تیکت
- اعمال فیلتر روی کل پوشه `/Tickets` با **Convention** (بدون نوشتن Attribute روی تک‌تک صفحات)
- جمع‌بندی Conventionهای استفاده‌شده در پروژه

## 📚 ۱) فیلتر فعالیت: `Filters/TicketActivityFilter.cs`
```csharp
public class TicketActivityFilter : IAsyncPageFilter, IOrderedFilter
{
    private readonly ILogger<TicketActivityFilter> _logger;

    public TicketActivityFilter(ILogger<TicketActivityFilter> logger)
    {
        _logger = logger;
    }

    public int Order => 50;   // عدد کمتر = اجرای زودتر

    public Task OnPageHandlerSelectionAsync(PageHandlerSelectedContext context)
        => Task.CompletedTask;

    public async Task OnPageHandlerExecutionAsync(
        PageHandlerExecutingContext context,
        PageHandlerExecutionDelegate next)
    {
        var stopwatch = Stopwatch.StartNew();
        var page = context.ActionDescriptor.ViewEnginePath;
        var handler = context.HandlerMethod?.Name ?? "None";
        var user = context.HttpContext.User.Identity?.Name ?? "مهمان";

        // هدر HTTP باید ASCII باشد؛ پس نام صفحه و Handler را در هدر می‌گذاریم
        context.HttpContext.Response.Headers["X-Ticket-Audit"] = $"{page}:{handler}";

        _logger.LogInformation(
            "[TicketAudit] کاربر {User} صفحه {Page} با Handler {Handler} را اجرا کرد.",
            user, page, handler);

        await next();   // اجرای Handler

        stopwatch.Stop();
        _logger.LogInformation(
            "[TicketAudit] پایان اجرای {Page} ({Handler}) - مدت: {Elapsed} میلی‌ثانیه",
            page, handler, stopwatch.ElapsedMilliseconds);
    }
}
```

### نکات
- فیلتر از `IAsyncPageFilter` ارث‌بری می‌کند و قبل و بعد از `await next()` کد اجرا می‌کند.
- `ViewEnginePath` برای صفحه `Pages/Tickets/Index.cshtml` برابر `/Tickets/Index` و برای `Details` برابر `/Tickets/Details` است.
- مقدار `Order = 50` ترتیب اجرای فیلتر نسبت به فیلترهای دیگر را مشخص می‌کند.
- برای استفاده از `ILogger` در فیلتر، فیلتر باید در DI ثبت شود:
```csharp
builder.Services.AddScoped<TicketActivityFilter>();
```

## 📚 ۲) اعمال فیلتر روی یک پوشه با Convention
در `Program.cs`:
```csharp
builder.Services
    .AddRazorPages(options =>
    {
        // همه صفحات /Tickets نیازمند ورود کاربر
        options.Conventions.AuthorizeFolder("/Tickets");

        // همه صفحات /Account نیازمند ورود، به‌جز Login و AccessDenied
        options.Conventions.AuthorizeFolder("/Account");
        options.Conventions.AllowAnonymousToPage("/Account/Login");
        options.Conventions.AllowAnonymousToPage("/Account/AccessDenied");

        // افزودن TicketActivityFilter به همه صفحات /Tickets از طریق Convention
        options.Conventions.AddFolderApplicationModelConvention("/Tickets", model =>
        {
            model.Filters.Add(new ServiceFilterAttribute(typeof(TicketActivityFilter)));
        });
    });
```
با همین چند خط، صفحات `Index`، `Details`، `Create`، `Edit` و `Delete` همگی بدون هیچ Attributeی صاحب این فیلتر می‌شوند.

چرا `ServiceFilterAttribute`؟ چون فیلتر وابستگی (`ILogger`) دارد و باید از DI ساخته شود.

## 📚 ۳) همه Conventionهای پروژه در یک نگاه
| Convention | کار |
|---|---|
| `AuthorizeFolder("/Tickets")` | همه صفحات تیکت نیازمند ورود |
| `AuthorizeFolder("/Account")` | همه صفحات حساب نیازمند ورود |
| `AllowAnonymousToPage("/Account/Login")` | ورود برای مهمان باز است |
| `AllowAnonymousToPage("/Account/AccessDenied")` | صفحه عدم دسترسی برای همه باز است |
| `AddFolderApplicationModelConvention("/Tickets", ...)` | افزودن `TicketActivityFilter` به همه صفحات تیکت |

## 🧪 قابل تست
پس از ورود با هر کاربر:
```bash
# هدر فیلتر روی فهرست تیکت‌ها
curl -b cookies.txt -D - -o /dev/null http://localhost:5102/Tickets
# X-Ticket-Audit: /Tickets/Index:None

# روی جزئیات
curl -b cookies.txt -D - -o /dev/null http://localhost:5102/Tickets/Details/1
# X-Ticket-Audit: /Tickets/Details:None

# روی POST یک Handler
# X-Ticket-Audit: /Tickets/Details:OnPostReply
```
در لاگ برنامه (`dotnet run`) هم پیام‌های `[TicketAudit]` با نام کاربر، صفحه، Handler و زمان اجرا ثبت می‌شوند.

## 📚 جمع‌بندی فصل دوم
در این فصل یک پروژه کامل ساختیم که تقریباً همه مفاهیم فصل اول را در خود دارد:

| مفهوم فصل اول | استفاده در پروژه تیکت |
|---|---|
| PageModel و Handlerها | `CreateModel`، `DetailsModel` با دو Handler |
| Routing و پارامترها | `@page "{id:int}"` در Details/Edit/Delete |
| Model Binding و Query String | جست‌وجو و فیلترها در `Tickets/Index` |
| Validation و Input Model | `TicketInputModel`، `ReplyInputModel`، `LoginInputModel` |
| Anti-forgery | همه فرم‌های POST، خروج با POST |
| TempData | پیام‌های موفقیت (`Toast`) بعد از Redirect |
| Layout و Partial | `_Layout`، `_StatusBadge`، `_PriorityBadge` |
| EF Core و SQLite | `AppDbContext`، Seed، `Include`، `AsNoTracking` |
| ModelState | مدیریت خطای فرم‌های چندگانه در `Details` |
| احراز هویت و نقش‌ها | Cookie Authentication + سه نقش |
| Page Filter و Convention | `TicketActivityFilter` روی پوشه `/Tickets` |
| مدیریت خطاها | `UseStatusCodePagesWithReExecute` و `StatusCode` |

## 📂 فایل‌های این جلسه
- [Filters/TicketActivityFilter.cs](../../src/Chapter02.TicketingSystem/Filters/TicketActivityFilter.cs)
- [Program.cs](../../src/Chapter02.TicketingSystem/Program.cs)
- [Pages/Tickets/Index.cshtml.cs](../../src/Chapter02.TicketingSystem/Pages/Tickets/Index.cshtml.cs)
- [Pages/Tickets/Details.cshtml.cs](../../src/Chapter02.TicketingSystem/Pages/Tickets/Details.cshtml.cs)

## ✅ خلاصه
- `AddFolderApplicationModelConvention` فیلترها را روی کل یک پوشه اعمال می‌کند.
- فیلترهای دارای وابستگی باید در DI ثبت و با `ServiceFilter` استفاده شوند.
- Conventionها پیکربندی دسترسی و فیلترها را متمرکز و تمیز نگه می‌دارند.
