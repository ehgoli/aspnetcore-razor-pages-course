# جلسه ۵: درک عمیق Page Model و آشنایی با فایل `.cshtml.cs`

## 🎯 هدف این جلسه
- شناخت کلاس PageModel و رابطه آن با فایل `.cshtml`
- یاد گرفتن `@model`، `Handler`ها و `[BindProperty]`

## 📚 PageModel چیست؟

هر صفحه دو فایل دارد:

**۱) فایل ظاهر:** `Pages/About.cshtml`
```cshtml
@page
@model RazorPagesDemo.Pages.AboutModel

<h1>@Model.Title</h1>
<p>@Model.Message</p>
```

**۲) فایل منطق:** `Pages/About.cshtml.cs`
```csharp
public class AboutModel : PageModel
{
    public string Title { get; } = "درباره دوره";
    public string Message { get; } = "این یک صفحه نمونه است.";

    public void OnGet()
    {
        // در زمان درخواست GET اجرا می‌شود
    }
}
```

- کلاس باید از `PageModel` ارث‌بری کند (معمولاً نام کلاس با `Model` تمام می‌شود).
- `@model` در بالای فایل `.cshtml` مشخص می‌کند این صفحه با کدام کلاس کار می‌کند.
- هر `public` property یا متد در PageModel از داخل View قابل دسترسی است.

## 💻 اتصال داده و فرم با `[BindProperty]`

در صفحه ثبت بازخورد (`Pages/Feedback/Create.cshtml.cs`):

```csharp
public class CreateModel : PageModel
{
    [BindProperty]
    public FeedbackInputModel Input { get; set; } = new();

    [TempData]
    public string? SuccessMessage { get; set; }

    public void OnGet() { }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            return Page();   // نمایش دوباره فرم همراه با خطاها
        }

        SuccessMessage = $"ممنون {Input.FullName} عزیز! پیام شما دریافت شد.";
        return RedirectToPage();  // الگوی PRG
    }
}
```

- `OnGet` برای درخواست GET و `OnPost` برای درخواست POST اجرا می‌شود.
- `[BindProperty]` باعث می‌شود مقادیر فرم به‌صورت خودکار در properties پر شوند.
- `Page()` صفحه را رندر می‌کند و `RedirectToPage` کاربر را به صفحه دیگر می‌فرستد.

## 📂 فایل‌های این جلسه
- [Pages/About.cshtml](../../src/Chapter01.RazorPagesDemo/Pages/About.cshtml)
- [Pages/About.cshtml.cs](../../src/Chapter01.RazorPagesDemo/Pages/About.cshtml.cs)
- [Pages/Feedback/Create.cshtml](../../src/Chapter01.RazorPagesDemo/Pages/Feedback/Create.cshtml)
- [Pages/Feedback/Create.cshtml.cs](../../src/Chapter01.RazorPagesDemo/Pages/Feedback/Create.cshtml.cs)
- [InputModels/FeedbackInputModel.cs](../../src/Chapter01.RazorPagesDemo/InputModels/FeedbackInputModel.cs)

## ✅ خلاصه
- هر صفحه یک کلاس PageModel دارد که در فایل `.cshtml.cs` قرار می‌گیرد.
- Handlerها متدهایی هستند که در پاسخ به درخواست‌های GET/POST اجرا می‌شوند.
- `[BindProperty]` اتصال خودکار داده‌های فرم به مدل را انجام می‌دهد.
