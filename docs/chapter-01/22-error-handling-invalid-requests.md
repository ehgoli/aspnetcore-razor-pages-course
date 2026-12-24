# جلسه ۲۲: مدیریت خطاها و رفتار مناسب برای درخواست‌های نامعتبر

## 🎯 هدف این جلسه
- برگرداندن کدهای وضعیت درست برای درخواست‌های نامعتبر
- نمایش صفحه خطای یکپارچه برای ۴۰۴، ۴۰۰، ۴۰۳ و ...

## 📚 ۱) برگرداندن کد وضعیت از Handler
```csharp
if (Product is null)
{
    return NotFound();     // 404 Not Found
}
```
اگر مسیر `/Products/Details/999` درخواست شود، محصولی وجود ندارد و `NotFound()` برگردانده می‌شود.

## 📚 ۲) Middleware صفحه‌های وضعیت
در `Program.cs`:
```csharp
app.UseStatusCodePagesWithReExecute("/Errors/StatusCode", "?code={0}");
```
این Middleware هر پاسخی که **کد خطا (۴۰۰ تا ۵۹۹) و بدنه ندارد** را می‌گیرد و درخواست را با همان کد اصلی به صفحه `/Errors/StatusCode?code=...` دوباره اجرا (Re-execute) می‌کند.

- کد وضعیت اصلی حفظ می‌شود؛ مثلاً `/Products/Details/999` هم صفحه فارسی ۴۰۴ را نشان می‌دهد و هم وضعیت HTTP آن `404` باقی می‌ماند.
- آدرس مرورگر تغییر نمی‌کند.

## 📚 ۳) صفحه یکپارچه خطا: `Pages/Errors/StatusCode.cshtml.cs`
```csharp
[IgnoreAntiforgeryToken]   // چون ممکن است درخواست اصلی POST و بدون توکن باشد
public class StatusCodeModel : PageModel
{
    public int Code { get; private set; }
    public string Title { get; private set; } = "";
    public string Message { get; private set; } = "";

    public void OnGet(int? code) => Load(code);
    public void OnPost(int? code) => Load(code);   // Middleware متد اصلی را حفظ می‌کند

    private void Load(int? code)
    {
        Code = code ?? 404;
        (Title, Message) = Code switch
        {
            400 => ("درخواست نامعتبر (400)", "اطلاعات ارسال‌شده معتبر نیست یا درخواست ناقص است."),
            403 => ("دسترسی غیرمجاز (403)", "شما اجازه مشاهده این صفحه یا انجام این عملیات را ندارید."),
            404 => ("صفحه پیدا نشد (404)", "صفحه‌ای که به دنبال آن هستید وجود ندارد یا حذف شده است."),
            405 => ("روش غیرمجاز (405)", "این آدرس با روش ارسال درخواست فعلی پشتیبانی نمی‌کند."),
            _ => ($"خطای {Code}", "مشکلی در پردازش درخواست شما پیش آمد.")
        };
    }
}
```
نکته مهم: `UseStatusCodePagesWithReExecute` متد HTTP را تغییر نمی‌دهد؛ یعنی اگر درخواست اصلی POST بوده، صفحه خطا با درخواست POST اجرا می‌شود؛ پس باید Handler `OnPost` هم داشته باشیم و توکن Anti-forgery را نادیده بگیریم.

## 📚 ۴) خطاهای پیش‌بینی‌نشده (500)
در محیط Production:
```csharp
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}
```
در محیط Development، صفحه خطای توسعه‌دهنده (Developer Exception Page) نمایش داده می‌شود تا جزئیات خطا را ببینید.

## 🧪 تست‌های انجام‌شده
- `/Products/Details/999` → کد `404` + صفحه فارسی «صفحه پیدا نشد (404)»
- `/no-such-page` → کد `404` + همان صفحه
- دکمه‌های `ResultsDemo` برای `NotFound`، `BadRequest` و `StatusCode(418)` → صفحه خطای متناسب با همان کد

## 📂 فایل‌های این جلسه
- [Program.cs](../../src/Chapter01.RazorPagesDemo/Program.cs)
- [Pages/Errors/StatusCode.cshtml](../../src/Chapter01.RazorPagesDemo/Pages/Errors/StatusCode.cshtml)
- [Pages/Errors/StatusCode.cshtml.cs](../../src/Chapter01.RazorPagesDemo/Pages/Errors/StatusCode.cshtml.cs)
- [Pages/Error.cshtml](../../src/Chapter01.RazorPagesDemo/Pages/Error.cshtml)
- [Pages/Products/Details.cshtml.cs](../../src/Chapter01.RazorPagesDemo/Pages/Products/Details.cshtml.cs)

## ✅ خلاصه
- برای درخواست‌های نامعتبر از `NotFound()`، `BadRequest()` و ... استفاده کنید.
- `UseStatusCodePagesWithReExecute` صفحه خطای یکپارچه را بدون تغییر کد وضعیت و آدرس نمایش می‌دهد.
- صفحه خطا باید `OnPost` و `[IgnoreAntiforgeryToken]` داشته باشد.
