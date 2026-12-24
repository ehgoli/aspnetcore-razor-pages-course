# جلسه ۱۸: اعتبارسنجی سمت کاربر با `PageRemoteAttribute` در Razor Pages

## 🎯 هدف این جلسه
- بررسی آنلاین یک مقدار (مثل نام کاربری) قبل از ارسال کل فرم
- استفاده از `[PageRemote]` و تعریف Handler مخصوص آن

## 📚 Remote Validation چیست؟
فرض کنید کاربر در فرم ثبت‌نام نام کاربری `admin` را تایپ می‌کند. به‌جای اینکه کل فرم را ارسال کند و بعد از پاسخ سرور متوجه شود این نام رزرو شده، **jQuery Validation** به‌صورت خودکار یک درخواست کوچک به سرور می‌فرستد و می‌پرسد آیا این نام آزاد است؟

مزیت: تجربه کاربری بهتر و جلوگیری از رفت‌وبرگشت غیرضروری.

## 💻 تعریف ویژگی `[PageRemote]` روی خاصیت PageModel
فایل `Pages/Account/Register.cshtml.cs`:

```csharp
[BindProperty]
[Required(ErrorMessage = "نام کاربری را وارد کنید.")]
[StringLength(20, MinimumLength = 3, ...)]
[RegularExpression("^[a-zA-Z0-9_]+$", ...)]
[Display(Name = "نام کاربری")]
[PageRemote(
    ErrorMessage = "این نام کاربری قبلاً رزرو شده است.",
    PageHandler = "CheckUserName",                 // → OnPostCheckUserName
    HttpMethod = "post",
    AdditionalFields = "__RequestVerificationToken")]
public string UserName { get; set; } = string.Empty;
```

نکته‌ها:
- `PageHandler = "CheckUserName"` یعنی درخواست به `?handler=CheckUserName` ارسال می‌شود.
- `AdditionalFields = "__RequestVerificationToken"` توکن Anti-forgery را همراه درخواست می‌فرستد تا سرور درخواست را معتبر بداند.
- این ویژگی فقط در Razor Pages استفاده می‌شود (`PageRemoteAttribute`)؛ در MVC معادل آن `[Remote]` است.

## 💻 تعریف Handler پاسخ‌دهنده
```csharp
// نام متد = On + Post + نام PageHandler → OnPostCheckUserName
public JsonResult OnPostCheckUserName(string userName)
{
    var isAvailable = !_users.IsUserNameTaken(userName ?? string.Empty);
    return new JsonResult(isAvailable);   // true = معتبر، false = خطا
}
```
- خروجی باید JSON و از نوع `true/false` باشد.
- در این دمو نام‌های `admin`، `user`، `test` و `support` رزرو شده‌اند.

## 💻 بخش View
```cshtml
<div class="mb-3">
    <label asp-for="UserName" class="form-label"></label>
    <input asp-for="UserName" class="form-control" autocomplete="username" />
    <span asp-validation-for="UserName" class="text-danger"></span>
</div>

@section Scripts {
    <partial name="_ValidationScriptsPartial" />
}
```
بدون بارگذاری اسکریپت‌های `jquery.validate` و `jquery.validate.unobtrusive`، این ویژگی در مرورگر کار نمی‌کند.

## 🧪 تست دستی با curl
- ارسال POST به `/Account/Register?handler=CheckUserName` با `UserName=admin` و توکن → پاسخ `false`
- با `UserName=newuser` → پاسخ `true`
- بدون توکن Anti-forgery → پاسخ `400`

## 📂 فایل‌های این جلسه
- [Pages/Account/Register.cshtml](../../src/Chapter01.RazorPagesDemo/Pages/Account/Register.cshtml)
- [Pages/Account/Register.cshtml.cs](../../src/Chapter01.RazorPagesDemo/Pages/Account/Register.cshtml.cs)
- [Services/DemoUserStore.cs](../../src/Chapter01.RazorPagesDemo/Services/DemoUserStore.cs)
- [Pages/Shared/_ValidationScriptsPartial.cshtml](../../src/Chapter01.RazorPagesDemo/Pages/Shared/_ValidationScriptsPartial.cshtml)

## ✅ خلاصه
- `[PageRemote]` یک اعتبارسنجی آنلاین سمت کاربر با پشتوانه سرور است.
- Handler مربوطه با نام `OnPost{PageHandler}` نوشته می‌شود و `true/false` برمی‌گرداند.
- توکن Anti-forgery را با `AdditionalFields` همراه کنید.
