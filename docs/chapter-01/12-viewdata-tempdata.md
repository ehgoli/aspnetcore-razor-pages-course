# جلسه ۱۲: انتقال داده با ViewData و TempData در Razor Pages

## 🎯 هدف این جلسه
- انتقال داده از PageModel به View با `ViewData`
- انتقال پیام بین دو درخواست (بعد از Redirect) با `TempData`

## 📚 ViewData
- یک دیکشنری پویا (`dynamic`) روی `PageModel` است که فقط در **همان درخواست** معتبر است.
- برای انتقال اطلاعات ساده مثل عنوان صفحه (`ViewData["Title"]`) به Layout یا View.

```csharp
public void OnGet()
{
    ViewData["Message"] = "این مقدار با ViewData در همین درخواست ارسال شده است.";
}
```

```cshtml
<p>@ViewData["Message"]</p>
```

## 📚 TempData
- برای انتقال داده به **درخواست بعدی** (مثلاً بعد از `RedirectToPage`) استفاده می‌شود.
- بعد از خوانده شدن، به‌صورت خودکار پاک می‌شود.
- معمولاً برای نمایش پیام موفقیت یا خطا بعد از عملیات (ثبت، ویرایش، حذف) به کار می‌رود.
- در این پروژه TempData به‌صورت پیش‌فرض روی کوکی ذخیره می‌شود و می‌تواند یک Property با Attribute `[TempData]` باشد.

```csharp
public class ViewDataDemoModel : PageModel
{
    [TempData]
    public string? FlashMessage { get; set; }

    public IActionResult OnPost()
    {
        FlashMessage = "این پیام با TempData ارسال شد و بعد از Redirect نمایش داده می‌شود.";
        return RedirectToPage();   // الگوی PRG
    }
}
```

```cshtml
@if (!string.IsNullOrEmpty(Model.FlashMessage))
{
    <div class="alert alert-success">@Model.FlashMessage</div>
}
```

## 💻 نمونه دیگر در پروژه
در صفحه چندمرحله‌ای ثبت درخواست (`Pages/Requests/New`) بعد از ثبت موفق:
```csharp
TempData["Toast"] = $"درخواست «{Input.Title}» با موفقیت ثبت شد.";
return RedirectToPage("Index");
```
و در `Pages/Requests/Index.cshtml`:
```cshtml
@{ var toast = TempData["Toast"] as string; }
@if (!string.IsNullOrEmpty(toast)) { <div class="alert alert-success">@toast</div> }
```

## ⚠️ نکته
برای داده‌های ساختاریافته و امن، بهتر است به‌جای ViewData از Propertyهای قویاً تایپ‌شده در PageModel استفاده کنید. ViewData برای مقادیر ساده (مثل Title) مناسب است.

## 📂 فایل‌های این جلسه
- [Pages/ViewDataDemo.cshtml](../../src/Chapter01.RazorPagesDemo/Pages/ViewDataDemo.cshtml)
- [Pages/ViewDataDemo.cshtml.cs](../../src/Chapter01.RazorPagesDemo/Pages/ViewDataDemo.cshtml.cs)
- [Pages/Requests/New.cshtml.cs](../../src/Chapter01.RazorPagesDemo/Pages/Requests/New.cshtml.cs)
- [Pages/Requests/Index.cshtml](../../src/Chapter01.RazorPagesDemo/Pages/Requests/Index.cshtml)

## ✅ خلاصه
- ViewData فقط برای همان درخواست است (مثل عنوان صفحه).
- TempData بین دو درخواست زنده می‌ماند و بعد از خوانده شدن پاک می‌شود.
- الگوی درست بعد از POST: ذخیره پیام در TempData → Redirect → نمایش در GET بعدی.
