# جلسه ۹: آشنایی با Page Handler

## 🎯 هدف این جلسه
- تعریف چند Handler در یک صفحه
- فراخوانی Handlerهای نام‌دار از داخل فرم

## 📚 Handler چیست؟
Handler متدی در PageModel است که در پاسخ به یک درخواست اجرا می‌شود. نام Handler با `On` + نوع درخواست + نام دلخواه ساخته می‌شود:

| متد | چه زمانی اجرا می‌شود؟ |
|---|---|
| `OnGet()` / `OnGetAsync()` | درخواست GET ساده |
| `OnGetById(int id)` | درخواست GET با `?handler=ById` |
| `OnPost()` / `OnPostAsync()` | ارسال فرم POST ساده |
| `OnPostApprove()` | ارسال فرم به `?handler=Approve` |
| `OnPostDelete(int id)` | ارسال فرم به `?handler=Delete` |

## 💻 نمونه: Pages/HandlersDemo.cshtml.cs
```csharp
public class HandlersDemoModel : PageModel
{
    public string CurrentHandler { get; private set; } = "OnGet";

    public void OnGet() { }

    public IActionResult OnPostApprove()
    {
        CurrentHandler = nameof(OnPostApprove);
        return Page();   // نمایش دوباره همان صفحه
    }

    public IActionResult OnPostReject()
    {
        TempData["Message"] = "Handler رد اجرا شد.";
        return RedirectToPage();  // الگوی PRG: Redirect after Post
    }
}
```

## 💻 فراخوانی Handler از فرم
```cshtml
<form method="post">
    <button type="submit" asp-page-handler="Approve">تأیید</button>
    <button type="submit" asp-page-handler="Reject">رد</button>
</form>
```
Tag Helper `asp-page-handler` آدرس فرم را به‌صورت خودکار به چیزی شبیه `/HandlersDemo?handler=Approve` تبدیل می‌کند.

## ⚠️ نکته مهم: تفاوت `asp-page-handler` و `name="handler"`
- روش درست در Razor Pages استفاده از `asp-page-handler` است.
- در لینک‌ها هم می‌توانید از `asp-page-handler="Approve"` استفاده کنید (البته تغییر وضعیت بهتر است با POST باشد).

## 🎯 چرا چند Handler؟
در یک صفحه مثل «جزئیات محصول» ممکن است چند عملیات مختلف داشته باشیم:
- ثبت پاسخ
- تغییر وضعیت
- حذف
به‌جای ساخت چند Controller، همه را به‌صورت Handlerهای نام‌دار در همان PageModel داریم (نمونه کامل در پروژه فصل دوم، صفحه `Tickets/Details`).

## 📂 فایل‌های این جلسه
- [Pages/HandlersDemo.cshtml](../../src/Chapter01.RazorPagesDemo/Pages/HandlersDemo.cshtml)
- [Pages/HandlersDemo.cshtml.cs](../../src/Chapter01.RazorPagesDemo/Pages/HandlersDemo.cshtml.cs)
- [Pages/ResultsDemo.cshtml.cs](../../src/Chapter01.RazorPagesDemo/Pages/ResultsDemo.cshtml.cs)

## ✅ خلاصه
- Handlerها متدهای `OnGet...` و `OnPost...` در PageModel هستند.
- با `asp-page-handler` می‌توان Handler نام‌دار را از فرم صدا زد.
- برای عملیات موفق، الگوی PRG (Redirect after Post) را رعایت کنید.
