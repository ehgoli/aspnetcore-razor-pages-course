# جلسه ۱۰: آشنایی با انواع خروجی‌ها و Resultها در ASP.NET Core

## 🎯 هدف این جلسه
- شناخت `IActionResult` و Resultهای پرکاربرد
- برگرداندن صفحه، ریدایرکت، JSON، متن و کدهای وضعیت

## 📚 Resultها در یک نگاه
Handlerها معمولاً `IActionResult` برمی‌گردانند. مهم‌ترین‌ها:

| Result | کار | نمونه |
|---|---|---|
| `Page()` | رندر همین صفحه | `return Page();` |
| `RedirectToPage(...)` | هدایت به یک Razor Page | `return RedirectToPage("/Products/Index");` |
| `RedirectToPage("Details", new { id = 5 })` | هدایت با پارامتر مسیر | → `/Products/Details/5` |
| `Redirect(...)` / `LocalRedirect(...)` | هدایت به URL | `return LocalRedirect("/");` |
| `Json(...)` | برگرداندن JSON | `return new JsonResult(new { ok = true });` |
| `Content(...)` | برگرداندن متن ساده | `return Content("سلام");` |
| `NotFound()` | خطای ۴۰۴ | `return NotFound();` |
| `BadRequest()` | خطای ۴۰۰ | `return BadRequest();` |
| `StatusCode(418)` | هر کد وضعیت دلخواه | `return StatusCode(StatusCode, ...);` |
| `Forbid()` | خطای ۴۰۳ (دسترسی غیرمجاز) | `return Forbid();` |
| `File(...)` | ارسال فایل | `return File(bytes, "application/pdf");` |

## 💻 نمونه در Pages/ResultsDemo.cshtml.cs
```csharp
public IActionResult OnPostStayHere() => Page();

public IActionResult OnPostGoToProducts() => RedirectToPage("/Products/Index");

public IActionResult OnPostGoToProductDetails() =>
    RedirectToPage("/Products/Details", new { id = 1 });

public IActionResult OnPostJson() => new JsonResult(new
{
    message = "سلام از JsonResult!",
    handler = nameof(OnPostJson)
});

public IActionResult OnPostContent() => Content("این متن با ContentResult برگردانده شد.");

public IActionResult OnPostNotFound() => NotFound();

public IActionResult OnPostBadRequest() => BadRequest();

public IActionResult OnPostTeapot() => StatusCode(StatusCodes.Status418ImATeapot);
```

## 🔍 تفاوت `NotFound()` و `return Page()`
- `NotFound()` فقط کد وضعیت ۴۰۴ برمی‌گرداند (بدون بدنه). در پروژه ما Middleware کدهای وضعیت باعث می‌شود صفحه سفارشی ۴۰۴ نمایش داده شود (جلسه ۳۲).
- `Page()` بدنه HTML صفحه را برمی‌گرداند و کد وضعیت ۲۰۰ است.

## 📂 فایل‌های این جلسه
- [Pages/ResultsDemo.cshtml](../../src/Chapter01.RazorPagesDemo/Pages/ResultsDemo.cshtml)
- [Pages/ResultsDemo.cshtml.cs](../../src/Chapter01.RazorPagesDemo/Pages/ResultsDemo.cshtml.cs)
- [Pages/Products/Details.cshtml.cs](../../src/Chapter01.RazorPagesDemo/Pages/Products/Details.cshtml.cs)

## ✅ خلاصه
- Handlerها می‌توانند انواع مختلفی از Result برگردانند.
- برای هدایت داخلی از `RedirectToPage` و برای کدهای خطا از `NotFound`، `BadRequest`، `Forbid` و ... استفاده کنید.
