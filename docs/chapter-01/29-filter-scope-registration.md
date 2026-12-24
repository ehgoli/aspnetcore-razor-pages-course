# جلسه ۲۹: تعیین دامنه اعمال Page Filterها و نحوه ثبت آن‌ها

## 🎯 هدف این جلسه
- شناختن سه سطح اعمال فیلتر: سراسری (Global)، صفحه (PageModel/Handler)، پوشه (Convention)
- نحوه ثبت فیلترها و ترتیب اجرای آن‌ها

## 📚 سه دامنه (Scope) اعمال فیلتر

### ۱) سراسری (Global) — روی همه صفحات
در `Program.cs`:
```csharp
builder.Services
    .AddRazorPages(...)
    .AddMvcOptions(options =>
    {
        options.Filters.Add<GlobalHeaderFilter>();
    });
```
- `Filters.Add<T>()` فیلتر را برای همه صفحات فعال می‌کند. (برای فیلترهای بدون پارامتر یا با DI می‌توان از `Add<T>` یا نمونه استفاده کرد.)

### ۲) روی صفحه یا Handler — با Attribute
روی کلاس PageModel (همه Handlerها) یا روی یک متد Handler خاص:
```csharp
[PageLifecycleFilter]                     // Attribute بدون نیاز به DI
[ServiceFilter(typeof(PageAuditFilter))]  // فیلتر ثبت‌شده در DI
public class FiltersDemoModel : PageModel
{
    [TypeFilter(typeof(AnotherFilter))]   // فقط روی همین Handler
    public IActionResult OnPostPing() { ... }
}
```
- `[ServiceFilter(typeof(T))]` فیلتر را از **DI** می‌گیرد (پس باید `AddScoped<T>()` ثبت شده باشد).
- `[TypeFilter(typeof(T))]` فیلتر را با DI می‌سازد و می‌توانید `Arguments` هم بدهید.
- فیلتری که خودش از `Attribute` ارث‌بری کند (مثل `PageLifecycleFilter`) را می‌توان مستقیم `[PageLifecycleFilter]` نوشت.

### ۳) روی یک پوشه — با Convention
در `Program.cs`:
```csharp
options.Conventions.AddFolderApplicationModelConvention("/Requests", model =>
{
    // این فیلتر روی همه صفحات پوشه /Requests (و زیرپوشه‌هایش) اعمال می‌شود
    model.Filters.Add(new ServiceFilterAttribute(typeof(PageAuditFilter)));
});
```
در پروژه ما همه صفحات پوشه `Pages/Requests` (یعنی `New` و `Index`) بدون نوشتن Attribute روی خودشان، این فیلتر را دریافت می‌کنند.

## 📚 ثبت فیلترهای دارای DI
فیلتر `PageAuditFilter` سازنده‌ای با `ILogger` دارد؛ پس باید در DI ثبت شود:
```csharp
builder.Services.AddScoped<PageAuditFilter>();
```
`GlobalHeaderFilter` سازنده ساده دارد (بدون وابستگی) و با `Filters.Add<GlobalHeaderFilter>()` استفاده شده است.

## 📚 ترتیب اجرای فیلترها
- در هر گروه، فیلترهای پیاده‌ساز `IOrderedFilter` بر اساس `Order` (عدد کمتر = زودتر) اجرا می‌شوند.
- به‌صورت کلی، ترتیب دامنه‌ها: **Global → PageModel → Handler** (و در آخر فیلترهای Authorization قبل از Page Filterها اجرا می‌شوند).
- در پروژه دمو، `PageAuditFilter` مقدار `Order = 100` دارد.

## 🧪 نمونه‌های قابل تست
| درخواست | هدرهای فیلتر |
|---|---|
| `/` | `X-Course-Filter: GlobalHeaderFilter` |
| `/FiltersDemo` | `X-Course-Filter` + `X-Filter-Lifecycle` + `X-Page-Audit: /FiltersDemo:None` |
| `/Requests/Index` (پس از ورود) | `X-Course-Filter` + `X-Page-Audit: /Requests/Index:None` |
| `/Requests/New` در POST `?handler=Next` | `X-Page-Audit: /Requests/New:OnPostNext` |

## 📂 فایل‌های این جلسه
- [Program.cs](../../src/Chapter01.RazorPagesDemo/Program.cs)
- [Filters/GlobalHeaderFilter.cs](../../src/Chapter01.RazorPagesDemo/Filters/GlobalHeaderFilter.cs)
- [Filters/PageAuditFilter.cs](../../src/Chapter01.RazorPagesDemo/Filters/PageAuditFilter.cs)
- [Pages/Requests/New.cshtml.cs](../../src/Chapter01.RazorPagesDemo/Pages/Requests/New.cshtml.cs)
- [Pages/Requests/Index.cshtml.cs](../../src/Chapter01.RazorPagesDemo/Pages/Requests/Index.cshtml.cs)

## ✅ خلاصه
- فیلترها را می‌توان سراسری (Global)، روی صفحه/Handler (Attribute) یا روی پوشه (Convention) اعمال کرد.
- فیلترهای دارای DI باید در `builder.Services` ثبت شوند و با `ServiceFilter`/`TypeFilter` استفاده شوند.
- `Order` و دامنه فیلتر، ترتیب اجرای آن‌ها را تعیین می‌کند.
