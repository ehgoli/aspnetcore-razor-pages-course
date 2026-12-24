# جلسه ۱۹: استفاده از Anti-forgery Token در Razor Pages

## 🎯 هدف این جلسه
- آشنایی با حمله CSRF و نقش Anti-forgery Token
- فهمیدن اینکه Razor Pages به‌صورت پیش‌فرض از ما محافظت می‌کند

## 📚 CSRF چیست؟
در حمله **CSRF (Cross-Site Request Forgery)**، یک سایت مخرب کاربر واردشده به سایت ما را فریب می‌دهد تا بدون اطلاع او یک فرم (مثلاً «حذف محصول» یا «خروج از حساب») را به سایت ما ارسال کند.

راه‌حل استاندارد: همراه هر فرم یک **توکن یکتا و مخفی** ارسال شود که فقط سایت ما آن را می‌داند.

## 📚 Razor Pages چه کار می‌کند؟
در Razor Pages:
- به‌صورت پیش‌فرض، همه درخواست‌های `POST` بررسی می‌شوند و وجود توکن معتبر **الزامی** است (برخلاف MVC که باید صراحتاً `[ValidateAntiForgeryToken]` بگذارید).
- Tag Helper فرم (`<form method="post">`) به‌صورت خودکار یک فیلد مخفی با نام `__RequestVerificationToken` داخل فرم قرار می‌دهد:

```html
<form method="post">
    <input name="__RequestVerificationToken" type="hidden" value="CfDJ8..." />
    ...
</form>
```

- اگر درخواست POST بدون توکن معتبر ارسال شود، سرور پاسخ **400 Bad Request** می‌دهد.
- در تست curl دیدیم: ارسال POST به `/Products/Create` بدون توکن → وضعیت `400`.

## 💻 نمونه‌های عملی در پروژه
### ۱) فرم‌های POST
همه فرم‌های ثبت/ویرایش/حذف فقط `<form method="post">` دارند و توکن خودکار تزریق می‌شود؛ مثلاً فرم خروج در Layout:
```cshtml
<form method="post" asp-page="/Account/Logout" class="d-inline">
    <button type="submit" class="btn btn-sm btn-outline-light">خروج</button>
</form>
```
خروج با POST انجام می‌شود تا با یک لینک یا تصویر خارجی (CSRF) کاربر به‌صورت ناخواسته خارج نشود.

### ۲) نادیده گرفتن توکن: `[IgnoreAntiforgeryToken]`
در صفحه `Pages/Errors/StatusCode.cshtml.cs` این ویژگی را می‌بینید:
```csharp
[IgnoreAntiforgeryToken]
public class StatusCodeModel : PageModel
{
    public void OnGet(int? code) => Load(code);
    public void OnPost(int? code) => Load(code);
}
```
چرا؟ چون این صفحه از طریق `UseStatusCodePagesWithReExecute` برای درخواست‌های POSTی اجرا می‌شود که ممکن است اصلاً توکن نداشته باشند (مثلاً یک POST نامعتبر که خودش خطا داده). اگر توکن اجباری بود، خود صفحه خطا هم ۴۰۰ می‌شد.

### ۳) `PageRemote` و توکن
در جلسه ۱۸ دیدیم که در `[PageRemote]` باید `AdditionalFields = "__RequestVerificationToken"` را قرار دهیم تا درخواست اعتبارسنجی از راه دور رد نشود.

## ⚠️ نکته امنیتی
از توکن Anti-forgery فقط برای درخواست‌های تغییردهنده وضعیت (POST/PUT/DELETE) استفاده می‌شود؛ درخواست‌های GET باید فقط خواندنی باشند و هرگز عملیات حذف یا تغییر انجام ندهند.

## 📂 فایل‌های این جلسه
- [Pages/Shared/_Layout.cshtml](../../src/Chapter01.RazorPagesDemo/Pages/Shared/_Layout.cshtml)
- [Pages/Account/Logout.cshtml.cs](../../src/Chapter01.RazorPagesDemo/Pages/Account/Logout.cshtml.cs)
- [Pages/Errors/StatusCode.cshtml.cs](../../src/Chapter01.RazorPagesDemo/Pages/Errors/StatusCode.cshtml.cs)
- [Pages/Account/Register.cshtml.cs](../../src/Chapter01.RazorPagesDemo/Pages/Account/Register.cshtml.cs)

## ✅ خلاصه
- Razor Pages به‌صورت پیش‌فرض POSTها را در برابر CSRF محافظت می‌کند.
- Tag Helper فرم، توکن را خودکار داخل فرم قرار می‌دهد.
- در موارد خاص (مثل صفحه خطای وضعیت) می‌توان با `[IgnoreAntiforgeryToken]` آن را غیرفعال کرد.
