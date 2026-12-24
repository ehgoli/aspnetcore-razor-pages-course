# جلسه ۱۷: مدیریت ModelState و اعتبارسنجی مقادیر ورودی در Page Model

## 🎯 هدف این جلسه
- اعتبارسنجی خودکار با DataAnnotations
- بررسی `ModelState.IsValid` و نمایش خطاها در View
- افزودن خطای دستی و اعتبارسنجی سفارشی

## 📚 اعتبارسنجی خودکار با DataAnnotations
کافی است روی propertyهای مدل Attribute قرار دهیم:

```csharp
public class Product
{
    [Required(ErrorMessage = "نام محصول را وارد کنید.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "نام محصول باید بین ۲ تا ۱۰۰ کاراکتر باشد.")]
    [Display(Name = "نام محصول")]
    public string Name { get; set; } = string.Empty;

    [Range(1000, 1000000000, ErrorMessage = "قیمت باید بین ۱٬۰۰۰ تا ۱٬۰۰۰٬۰۰۰٬۰۰۰ ریال باشد.")]
    [Display(Name = "قیمت (ریال)")]
    public long Price { get; set; }

    [Range(0, 100000, ErrorMessage = "موجودی نمی‌تواند منفی باشد.")]
    public int Stock { get; set; }
}
```

## 💻 بررسی ModelState در PageModel
```csharp
public IActionResult OnPost()
{
    if (!ModelState.IsValid)
    {
        return Page();   // فرم با پیام‌های خطا دوباره نمایش داده می‌شود
    }

    // افزودن خطای دستی (مثلاً بعد از بررسی در دیتابیس)
    if (Input.FullName.Trim() == "تست")
    {
        ModelState.AddModelError(nameof(Input.FullName), "این نام مجاز نیست (خطای سمت سرور).");
        return Page();
    }

    // ذخیره و ریدایرکت
    return RedirectToPage();
}
```

## 💻 نمایش خطاها در View
```cshtml
<div asp-validation-summary="All" class="text-danger"></div>

<div class="mb-3">
    <label asp-for="Input.FullName" class="form-label"></label>
    <input asp-for="Input.FullName" class="form-control" />
    <span asp-validation-for="Input.FullName" class="text-danger"></span>
</div>
```

## 📚 اعتبارسنجی سفارشی با `IValidatableObject`
وقتی قوانین یک فیلد به‌تنهایی کافی نیست (مثلاً بررسی محتوای پیام):
```csharp
public class FeedbackInputModel : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (!string.IsNullOrWhiteSpace(Message) && Message.Contains("تبلیغات"))
        {
            yield return new ValidationResult("ارسال پیام‌های تبلیغاتی مجاز نیست.", [nameof(Message)]);
        }
    }
}
```

## 💻 اعتبارسنجی سمت کاربر (Client-side)
با قرار دادن Partial اسکریپت‌های Validation در انتهای صفحه، همان قوانین DataAnnotations در مرورگر هم بدون رفت‌وبرگشت به سرور اجرا می‌شوند:
```cshtml
@section Scripts {
    <partial name="_ValidationScriptsPartial" />
}
```
⚠️ اعتبارسنجی سمت کاربر را هرگز جایگزین اعتبارسنجی سمت سرور نکنید؛ کاربر می‌تواند آن را دور بزند.

## 📂 فایل‌های این جلسه
- [Models/Product.cs](../../src/Chapter01.RazorPagesDemo/Models/Product.cs)
- [InputModels/FeedbackInputModel.cs](../../src/Chapter01.RazorPagesDemo/InputModels/FeedbackInputModel.cs)
- [Pages/Feedback/Create.cshtml](../../src/Chapter01.RazorPagesDemo/Pages/Feedback/Create.cshtml)
- [Pages/Feedback/Create.cshtml.cs](../../src/Chapter01.RazorPagesDemo/Pages/Feedback/Create.cshtml.cs)
- [Pages/Products/Create.cshtml](../../src/Chapter01.RazorPagesDemo/Pages/Products/Create.cshtml)

## ✅ خلاصه
- DataAnnotations + بررسی `ModelState.IsValid` ستون فقرات اعتبارسنجی در Razor Pages است.
- خطاهای دستی با `ModelState.AddModelError` اضافه می‌شوند.
- خطاها با `asp-validation-summary` و `asp-validation-for` در View نمایش داده می‌شوند.
