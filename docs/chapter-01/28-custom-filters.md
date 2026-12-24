# جلسه ۲۸: پیاده‌سازی و استفاده از فیلترهای اختصاصی Razor Pages

## 🎯 هدف این جلسه
- ساخت یک فیلتر Async سفارشی برای لاگ و اندازه‌گیری زمان
- تزریق وابستگی (Logger) به فیلتر و استفاده از آن در صفحه

## 💻 ۱) فیلتر ثبت لاگ: `Filters/PageAuditFilter.cs`
```csharp
public class PageAuditFilter : IAsyncPageFilter, IOrderedFilter
{
    private readonly ILogger<PageAuditFilter> _logger;

    public PageAuditFilter(ILogger<PageAuditFilter> logger)
    {
        _logger = logger;
    }

    public int Order => 100;   // عدد کمتر = اجرای زودتر

    public Task OnPageHandlerSelectionAsync(PageHandlerSelectedContext context)
    {
        _logger.LogInformation(
            "[PageAudit] Handler انتخاب شد: صفحه {Page} - Handler {Handler}",
            context.ActionDescriptor.ViewEnginePath,
            context.HandlerMethod?.Name ?? "(بدون Handler)");
        return Task.CompletedTask;
    }

    public async Task OnPageHandlerExecutionAsync(
        PageHandlerExecutingContext context,
        PageHandlerExecutionDelegate next)
    {
        var stopwatch = Stopwatch.StartNew();
        var page = context.ActionDescriptor.ViewEnginePath;
        var handler = context.HandlerMethod?.Name ?? "None";

        context.HttpContext.Response.Headers["X-Page-Audit"] = $"{page}:{handler}";
        _logger.LogInformation("[PageAudit] شروع اجرای {Page} ({Handler})", page, handler);

        await next();   // اجرای Handler

        stopwatch.Stop();
        _logger.LogInformation(
            "[PageAudit] پایان اجرای {Page} ({Handler}) - مدت: {Elapsed} میلی‌ثانیه",
            page, handler, stopwatch.ElapsedMilliseconds);
    }
}
```

### نکات مهم این فیلتر
- **`IOrderedFilter`**: با `Order` مشخص می‌کند فیلترها به چه ترتیبی اجرا شوند (عدد کوچک‌تر زودتر).
- **تزریق وابستگی**: چون فیلتر از DI ساخته می‌شود، `ILogger<PageAuditFilter>` تزریق می‌شود (ثبت `AddScoped<PageAuditFilter>()` در Program.cs).
- **هدر HTTP**: برای دیباگ، نام صفحه و Handler در هدر `X-Page-Audit` قرار می‌گیرد. دقت کنید هدر HTTP فقط کاراکترهای ASCII را می‌پذیرد؛ برای همین برای «بدون Handler» از `"None"` استفاده شده، نه متن فارسی.
- **قبل و بعد از `next()`**: کدهای قبل از `next()` قبل از Handler و کدهای بعد از آن بعد از Handler اجرا می‌شوند.

## 💻 ۲) فیلتر سراسری: `Filters/GlobalHeaderFilter.cs`
```csharp
public class GlobalHeaderFilter : IAsyncPageFilter
{
    public Task OnPageHandlerSelectionAsync(PageHandlerSelectedContext context)
        => Task.CompletedTask;

    public async Task OnPageHandlerExecutionAsync(
        PageHandlerExecutingContext context, PageHandlerExecutionDelegate next)
    {
        context.HttpContext.Response.Headers["X-Course-Filter"] = "GlobalHeaderFilter";
        await next();
    }
}
```
این فیلتر در `Program.cs` با `AddMvcOptions(options => options.Filters.Add<GlobalHeaderFilter>())` ثبت شده و روی **همه صفحات** اجرا می‌شود.

## 💻 ۳) استفاده از فیلترها در یک صفحه
فایل `Pages/FiltersDemo.cshtml.cs`:
```csharp
[PageLifecycleFilter]                                  // فیلتر Attribute (همزمان، بدون DI)
[ServiceFilter(typeof(PageAuditFilter))]               // فیلتر ثبت‌شده در DI
public class FiltersDemoModel : PageModel
{
    public void OnGet() { }

    public IActionResult OnPostPing()
    {
        TempData["Message"] = "Handler «OnPostPing» اجرا شد؛ فیلترها در این درخواست POST هم دوباره اجرا شدند.";
        return RedirectToPage();
    }
}
```

## 🧪 نتیجه تست
با درخواست `/FiltersDemo` هدرهای پاسخ به این شکل‌اند:
```
X-Filter-Lifecycle: Selected,Executing,Executed
X-Course-Filter: GlobalHeaderFilter
X-Page-Audit: /FiltersDemo:None
```
و برای درخواست POST با handler=Ping:
```
X-Page-Audit: /FiltersDemo:OnPostPing
```

## 📂 فایل‌های این جلسه
- [Filters/PageAuditFilter.cs](../../src/Chapter01.RazorPagesDemo/Filters/PageAuditFilter.cs)
- [Filters/GlobalHeaderFilter.cs](../../src/Chapter01.RazorPagesDemo/Filters/GlobalHeaderFilter.cs)
- [Filters/PageLifecycleFilter.cs](../../src/Chapter01.RazorPagesDemo/Filters/PageLifecycleFilter.cs)
- [Pages/FiltersDemo.cshtml.cs](../../src/Chapter01.RazorPagesDemo/Pages/FiltersDemo.cshtml.cs)
- [Program.cs](../../src/Chapter01.RazorPagesDemo/Program.cs)

## ✅ خلاصه
- فیلترهای اختصاصی Razor Pages از `IPageFilter` یا `IAsyncPageFilter` ارث‌می‌برند.
- با `IOrderedFilter` می‌توان ترتیب اجرای فیلترها را کنترل کرد.
- فیلترهای دارای DI را با `[ServiceFilter(typeof(MyFilter))]` اعمال کنید.
