# جلسه ۱۱: مدیریت خطاها و صفحات سفارشی ۴۰۴ و ۴۰۳

## 🎯 هدف این جلسه
- نمایش صفحه خطای فارسی و یکپارچه برای کدهای ۴۰۴، ۴۰۳، ۴۰۰ و ...
- نمایش صحیح کد وضعیت ۴۰۳ در صفحه AccessDenied
- مدیریت خطاهای پیش‌بینی‌نشده (۵۰۰)

## 📚 ۱) صفحه یکپارچه خطاها با Re-execute
در `Program.cs`:
```csharp
app.UseStatusCodePagesWithReExecute("/Errors/StatusCode", "?code={0}");
```
هر پاسخی که کد خطای ۴۰۰ تا ۵۹۹ و بدنه نداشته باشد، بدون تغییر آدرس مرورگر و با **حفظ کد وضعیت اصلی** از صفحه `/Errors/StatusCode?code=...` عبور داده می‌شود.

مثال‌ها:
- `NotFound()` در صفحه جزئیات یا حذف → `/Errors/StatusCode?code=404` با وضعیت HTTP `404`
- آدرس ناموجود `/no-such-page` → همان صفحه با وضعیت `404`
- `Forbid()` یا هدایت به AccessDenied → در نهایت `403`

## 📚 ۲) صفحه خطا: `Pages/Errors/StatusCode.cshtml.cs`
```csharp
[IgnoreAntiforgeryToken]
public class StatusCodeModel : PageModel
{
    public int Code { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Message { get; private set; } = string.Empty;

    public void OnGet(int? code) => Load(code);

    public void OnPost(int? code) => Load(code);   // درخواست اصلی ممکن است POST باشد

    private void Load(int? code)
    {
        Code = code ?? 404;

        (Title, Message) = Code switch
        {
            400 => ("درخواست نامعتبر (400)", "اطلاعات ارسال‌شده معتبر نیست یا درخواست ناقص است."),
            401 => ("ورود لازم است (401)", "برای مشاهده این بخش ابتدا باید وارد شوید."),
            403 => ("دسترسی غیرمجاز (403)", "شما اجازه مشاهده این صفحه یا انجام این عملیات را ندارید."),
            404 => ("صفحه پیدا نشد (404)", "صفحه یا تیکتی که به دنبال آن هستید وجود ندارد یا حذف شده است."),
            405 => ("روش غیرمجاز (405)", "این آدرس با روش ارسال درخواست فعلی پشتیبانی نمی‌کند."),
            _ => ($"خطای {Code}", "مشکلی در پردازش درخواست شما پیش آمد.")
        };
    }
}
```

### چرا `OnPost` و `[IgnoreAntiforgeryToken]`؟
Middleware صفحه‌های وضعیت، **متد HTTP اصلی** را حفظ می‌کند. اگر درخواست اصلی POST بوده باشد (مثلاً POST بدون توکن Anti-forgery که 400 می‌دهد)، صفحه خطا هم با POST اجرا می‌شود. پس باید Handler `OnPost` داشته باشیم و چون درخواست اصلی ممکن است توکن نداشته باشد، باید Anti-forgery را برای این صفحه نادیده بگیریم. در غیر این صورت خود صفحه خطا هم 400 می‌شود.

## 📚 ۳) صفحه AccessDenied و کد ۴۰۳ واقعی
در `Pages/Account/AccessDenied.cshtml.cs`:
```csharp
public class AccessDeniedModel : PageModel
{
    public void OnGet()
    {
        // کد وضعیت واقعی ۴۰۳ را حفظ می‌کنیم
        Response.StatusCode = StatusCodes.Status403Forbidden;
    }
}
```
- وقتی کاربری وارد شده اما نقش لازم را ندارد (مثلاً `user` می‌خواهد `/Tickets/Delete/1` را ببیند)، Cookie Authentication او را به `/Account/AccessDenied?ReturnUrl=...` هدایت می‌کند.
- این صفحه کد وضعیت را `403` قرار می‌دهد؛ پس مرورگر و ابزارها خطای دسترسی را می‌بینند، نه یک صفحه موفق 200.
- در `Pages/Shared/_Layout.cshtml` هم اگر کاربر واردشده باشد، نام و نقش او و دکمه خروج نمایش داده می‌شود.

## 📚 ۴) خطاهای پیش‌بینی‌نشده (۵۰۰)
در `Program.cs`:
```csharp
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}
```
- در محیط **Production**: خطاهای پیش‌بینی‌نشده به `/Error` هدایت می‌شوند.
- در محیط **Development**: صفحه Developer Exception Page با جزئیات کامل خطا نمایش داده می‌شود تا برنامه را دیباگ کنید.

> نکته برای پروژه نهایی: صفحه `/Error` در این پروژه دمو ساخته نشده است؛ در پروژه‌های واقعی یک Razor Page با نام `Pages/Error.cshtml` بسازید که پیام دوستانه‌ای نشان دهد (مثل صفحه StatusCode).

## 🧪 قابل تست
| درخواست | کد وضعیت | نمایش |
|---|---|---|
| `GET /Tickets/Details/999` (واردشده) | 404 | «صفحه پیدا نشد (404)» |
| `GET /no-such-page` | 404 | همان صفحه ۴۰۴ |
| `user` → `GET /Tickets/Delete/1` | 403 (پس از هدایت) | «دسترسی غیرمجاز» (AccessDenied) |
| `user` → `GET /Tickets/Details/1` (تیکت دیگری) | 403 | AccessDenied |
| `POST /Tickets/Create` بدون توکن | 400 | «درخواست نامعتبر (400)» |

## 📂 فایل‌های این جلسه
- [Program.cs](../../src/Chapter02.TicketingSystem/Program.cs)
- [Pages/Errors/StatusCode.cshtml](../../src/Chapter02.TicketingSystem/Pages/Errors/StatusCode.cshtml)
- [Pages/Errors/StatusCode.cshtml.cs](../../src/Chapter02.TicketingSystem/Pages/Errors/StatusCode.cshtml.cs)
- [Pages/Account/AccessDenied.cshtml](../../src/Chapter02.TicketingSystem/Pages/Account/AccessDenied.cshtml)
- [Pages/Account/AccessDenied.cshtml.cs](../../src/Chapter02.TicketingSystem/Pages/Account/AccessDenied.cshtml.cs)
- [Pages/Tickets/Details.cshtml.cs](../../src/Chapter02.TicketingSystem/Pages/Tickets/Details.cshtml.cs)

## ✅ خلاصه
- `UseStatusCodePagesWithReExecute` یک صفحه خطای یکپارچه و فارسی نمایش می‌دهد و کد وضعیت اصلی را حفظ می‌کند.
- صفحه خطا باید `OnPost` داشته باشد و `[IgnoreAntiforgeryToken]` بگیرد.
- در صفحه AccessDenied باید صریحاً `Response.StatusCode = 403` ست شود.
