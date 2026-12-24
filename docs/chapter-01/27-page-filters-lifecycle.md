# جلسه ۲۷: آشنایی با Page Filterها و بررسی چرخه حیات آن‌ها

## 🎯 هدف این جلسه
- فهمیدن اینکه Page Filter چیست و چه کاربردی دارد
- آشنایی با سه مرحله چرخه حیات فیلترها در Razor Pages

## 📚 Page Filter چیست؟
Filter (فیلتر) کدی است که **قبل یا بعد از اجرای Handler** یک صفحه اجرا می‌شود؛ بدون اینکه کد صفحات تغییر کند. کاربردها:
- ثبت لاگ و اندازه‌گیری زمان اجرای صفحات
- بررسی دسترسی (مثل Authorization)
- اضافه کردن هدر به پاسخ
- اعتبارسنجی سراسری
- تغییر نتیجه یا Short-circuit کردن اجرای Handler

برای MVC فیلترهای Authorization، Action و Result وجود دارد؛ اما در Razor Pages فیلترهای مخصوص صفحات `IPageFilter` و `IAsyncPageFilter` هستند.

## 📚 چرخه حیات (Lifecycle) یک Page Filter

### نسخه همزمان (Sync): `IPageFilter`
```csharp
public class MyFilter : IPageFilter
{
    public void OnPageHandlerSelected(PageHandlerSelectedContext context) { }
    public void OnPageHandlerExecuting(PageHandlerExecutingContext context) { }
    public void OnPageHandlerExecuted(PageHandlerExecutedContext context) { }
}
```

### نسخه غیرهمزمان (Async): `IAsyncPageFilter`
```csharp
public class MyAsyncFilter : IAsyncPageFilter
{
    public Task OnPageHandlerSelectionAsync(PageHandlerSelectedContext context) => Task.CompletedTask;

    public async Task OnPageHandlerExecutionAsync(
        PageHandlerExecutingContext context,
        PageHandlerExecutionDelegate next)
    {
        // قبل از اجرای Handler
        await next();   // اجرای ادامه خط لوله (و خود Handler)
        // بعد از اجرای Handler
    }
}
```

| مرحله | زمان اجرا |
|---|---|
| `OnPageHandlerSelected` | بعد از انتخاب Handler توسط Router، قبل از Model Binding |
| `OnPageHandlerExecuting` | بعد از Model Binding و Validation، قبل از اجرای Handler |
| `OnPageHandlerExecuted` | بعد از اجرای Handler، قبل از اجرای Result (رندر صفحه) |

## 💻 نمونه در پروژه: `Filters/PageLifecycleFilter.cs`
```csharp
public class PageLifecycleFilter : Attribute, IPageFilter
{
    public void OnPageHandlerSelected(PageHandlerSelectedContext context)
    {
        context.HttpContext.Response.Headers["X-Filter-Lifecycle"] = "Selected";
    }

    public void OnPageHandlerExecuting(PageHandlerExecutingContext context)
    {
        context.HttpContext.Response.Headers["X-Filter-Lifecycle"] =
            $"{context.HttpContext.Response.Headers["X-Filter-Lifecycle"]},Executing";
    }

    public void OnPageHandlerExecuted(PageHandlerExecutedContext context)
    {
        context.HttpContext.Response.Headers["X-Filter-Lifecycle"] =
            $"{context.HttpContext.Response.Headers["X-Filter-Lifecycle"]},Executed";
    }
}
```
این فیلتر در صفحه `Pages/FiltersDemo` اعمال شده است. با درخواست `/FiltersDemo` هدر پاسخ به این شکل است:
```
X-Filter-Lifecycle: Selected,Executing,Executed
```

## 📚 Short-circuit کردن (توقف اجرای Handler)
در `OnPageHandlerExecuting` (یا قبل از `next()` در نسخه Async) اگر `context.Result` را مقداردهی کنید، اجرای Handler متوقف می‌شود و همان Result برگردانده می‌شود:
```csharp
public void OnPageHandlerExecuting(PageHandlerExecutingContext context)
{
    if (!context.HttpContext.User.Identity?.IsAuthenticated ?? true)
    {
        context.Result = new RedirectToPageResult("/Account/Login");
    }
}
```

## 📂 فایل‌های این جلسه
- [Filters/PageLifecycleFilter.cs](../../src/Chapter01.RazorPagesDemo/Filters/PageLifecycleFilter.cs)
- [Filters/PageAuditFilter.cs](../../src/Chapter01.RazorPagesDemo/Filters/PageAuditFilter.cs)
- [Pages/FiltersDemo.cshtml](../../src/Chapter01.RazorPagesDemo/Pages/FiltersDemo.cshtml)
- [Pages/FiltersDemo.cshtml.cs](../../src/Chapter01.RazorPagesDemo/Pages/FiltersDemo.cshtml.cs)

## ✅ خلاصه
- فیلترها در سه مرحله اجرا می‌شوند: Selected → Executing → Executed.
- نسخه Async با `next()` کار می‌کند و برای عملیات ناهمگام مناسب‌تر است.
- با مقداردهی `context.Result` می‌توان اجرای Handler را متوقف کرد.
