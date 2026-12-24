# جلسه ۲۶: مدیریت درخواست‌های چندمرحله‌ای و سناریوهای دارای چند Handler

## 🎯 هدف این جلسه
- ساخت یک فرم چندمرحله‌ای (Wizard) در یک صفحه
- استفاده از چند Handler برای دکمه‌های «مرحله بعد»، «مرحله قبل» و «ثبت نهایی»

## 📚 سناریو
صفحه `Pages/Requests/New` یک درخواست پشتیبانی را در **۳ مرحله** ثبت می‌کند:
1. اطلاعات کلی: عنوان، دسته‌بندی، اولویت
2. شرح درخواست
3. بازبینی و ثبت نهایی

## 💻 PageModel: `Pages/Requests/New.cshtml.cs`

### ۱) مدل و شماره مرحله
```csharp
[BindProperty]
public SupportRequest Input { get; set; } = new();

[BindProperty(SupportsGet = true)]
public int Step { get; set; } = 1;
```
شماره مرحله در یک فیلد مخفی (`<input type="hidden" asp-for="Step" />`) بین مراحل رد و بدل می‌شود.

### ۲) سه Handler
```csharp
public IActionResult OnPostNext()          // دکمه «مرحله بعد»
{
    ModelState.Clear();   // فقط فیلدهای همین مرحله را دستی اعتبارسنجی می‌کنیم

    if (Step == 1)
    {
        if (!ValidateProperties(nameof(Input.Title), nameof(Input.Category)))
            return Page();
        Step = 2;
    }
    else if (Step == 2)
    {
        if (!ValidateProperties(nameof(Input.Description)))
            return Page();
        Step = 3;
    }

    return Page();
}

public IActionResult OnPostBack()          // دکمه «مرحله قبل»
{
    ModelState.Clear();
    if (Step > 1) Step--;
    return Page();
}

public async Task<IActionResult> OnPostSubmitAsync()   // دکمه «ثبت نهایی»
{
    ModelState.Clear();
    var step1Valid = ValidateProperties(nameof(Input.Title), nameof(Input.Category));
    var step2Valid = ValidateProperties(nameof(Input.Description));

    if (!step1Valid || !step2Valid)
    {
        Step = !step1Valid ? 1 : 2;
        return Page();
    }

    Input.Status = RequestStatus.Pending;
    Input.CreatedAt = DateTime.Now;
    Input.CreatedBy = User.Identity?.Name ?? "نامشخص";

    _db.SupportRequests.Add(Input);
    await _db.SaveChangesAsync();

    TempData["Toast"] = $"درخواست «{Input.Title}» با موفقیت ثبت شد.";
    return RedirectToPage("Index");
}
```

### ۳) اعتبارسنجی مرحله‌ای
چون مدل `SupportRequest` برای فیلدهای مراحل بعدی هنوز مقداری ندارد، اعتبارسنجی خودکار همه فیلدها خطا می‌دهد. برای همین `ModelState.Clear()` می‌کنیم و فقط propertyهای مرحله جاری را با `Validator.TryValidateProperty` بررسی می‌کنیم:
```csharp
private bool ValidateProperties(params string[] propertyNames)
{
    var isValid = true;
    foreach (var propertyName in propertyNames)
    {
        var property = typeof(SupportRequest).GetProperty(propertyName)!;
        var value = property.GetValue(Input);
        var results = new List<ValidationResult>();

        var propertyIsValid = Validator.TryValidateProperty(
            value,
            new ValidationContext(Input) { MemberName = propertyName },
            results);

        if (!propertyIsValid)
        {
            isValid = false;
            foreach (var result in results)
            {
                ModelState.AddModelError($"Input.{propertyName}", result.ErrorMessage ?? "مقدار معتبر نیست.");
            }
        }
    }
    return isValid;
}
```

## 💻 View: `Pages/Requests/New.cshtml`
- دکمه‌ها هر کدام یک Handler را صدا می‌زنند:
```cshtml
<button type="submit" class="btn btn-outline-secondary" asp-page-handler="Back">مرحله قبل</button>
<button type="submit" class="btn btn-primary" asp-page-handler="Next">مرحله بعد</button>
<button type="submit" class="btn btn-success" asp-page-handler="Submit">ثبت نهایی</button>
```
- در مراحل بعد، فیلدهای مراحل قبل به‌صورت `hidden` نگه‌داری می‌شوند تا با ارسال فرم از دست نروند:
```cshtml
@if (Model.Step == 1) { ... }
else
{
    <input type="hidden" asp-for="Input.Title" />
    <input type="hidden" asp-for="Input.Category" />
    <input type="hidden" asp-for="Input.Priority" />
}
```
- در مرحله ۳ خلاصه اطلاعات نمایش داده می‌شود و کاربر می‌تواند برگردد و اصلاح کند.

## 📂 فایل‌های این جلسه
- [Pages/Requests/New.cshtml](../../src/Chapter01.RazorPagesDemo/Pages/Requests/New.cshtml)
- [Pages/Requests/New.cshtml.cs](../../src/Chapter01.RazorPagesDemo/Pages/Requests/New.cshtml.cs)
- [Pages/Requests/Index.cshtml](../../src/Chapter01.RazorPagesDemo/Pages/Requests/Index.cshtml)
- [Pages/Requests/Index.cshtml.cs](../../src/Chapter01.RazorPagesDemo/Pages/Requests/Index.cshtml.cs)
- [Models/SupportRequest.cs](../../src/Chapter01.RazorPagesDemo/Models/SupportRequest.cs)

## ✅ خلاصه
- یک صفحه می‌تواند چند Handler داشته باشد: `Next`، `Back`، `Submit`.
- برای فرم‌های چندمرحله‌ای، فیلدهای مراحل قبل را در hidden نگه دارید و فقط فیلدهای مرحله جاری را اعتبارسنجی کنید.
- در پایان با ذخیره در دیتابیس + TempData + Redirect، الگوی PRG را کامل کنید.
