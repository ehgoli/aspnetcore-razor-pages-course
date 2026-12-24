# جلسه ۱۶: Model Binding و نحوه دریافت و ارسال اطلاعات به صفحه

## 🎯 هدف این جلسه
- فهمیدن اینکه داده‌های درخواست چطور به پارامترها و properties منتقل می‌شوند
- دریافت داده از Route، Query String و Form

## 📚 منابع Model Binding
Model Binding داده‌ها را از این منابع می‌خواند:
1. **Route Data** → مثل `/Products/Details/5` (پارامتر `id`)
2. **Query String** → مثل `/Products?Search=کتاب&Category=کتاب`
3. **Form Data** → فیلدهای فرم POST شده
4. **Headerها و Cookieها** (در موارد خاص با `[FromHeader]`، `[FromCookie]`)

## 💻 ۱) دریافت از Route
```csharp
public async Task<IActionResult> OnGetAsync(int id)
{
    // مقدار id از مسیر /Products/Details/5 خوانده می‌شود
}
```

## 💻 ۲) دریافت از Query String
```csharp
[BindProperty(SupportsGet = true)]
public string? Search { get; set; }

[BindProperty(SupportsGet = true)]
public string? Category { get; set; }
```
- بدون `SupportsGet = true`، `[BindProperty]` فقط روی درخواست POST کار می‌کند.
- در فرم جست‌وجو از متد `GET` استفاده می‌کنیم تا فیلترها در آدرس بمانند و قابل اشتراک‌گذاری باشند.

## 💻 ۳) دریافت از فرم (POST)
```csharp
[BindProperty]
public FeedbackInputModel Input { get; set; } = new();
```
فرم:
```cshtml
<form method="post">
    <input asp-for="Input.FullName" class="form-control" />
    <textarea asp-for="Input.Message" class="form-control"></textarea>
    <button type="submit">ارسال</button>
</form>
```
نام فیلدها باید با نام propertyها هم‌خوانی داشته باشد (Tag Helper `asp-for` خودش نام درست مثل `Input.FullName` را می‌سازد).

## 💻 ۴) پارامترهای Handler
```csharp
public IActionResult OnPostDelete(int id) { ... }
```
داده‌ها هم از فرم/Query و هم از Route خوانده می‌شوند.

## ⚠️ نکته امنیتی: Input Model به‌جای Binding به موجودیت
بهتر است فرم‌ها را به یک کلاس مخصوص (`FeedbackInputModel`، `TicketInputModel`) بایند کنیم، نه مستقیم به موجودیت دیتابیس؛ چون کاربر می‌تواند فیلدهای اضافه (مثل `Id` یا `CreatedAt`) را دستکاری کند (Overposting).

## 📂 فایل‌های این جلسه
- [Pages/Feedback/Create.cshtml.cs](../../src/Chapter01.RazorPagesDemo/Pages/Feedback/Create.cshtml.cs)
- [InputModels/FeedbackInputModel.cs](../../src/Chapter01.RazorPagesDemo/InputModels/FeedbackInputModel.cs)
- [Pages/Products/Index.cshtml.cs](../../src/Chapter01.RazorPagesDemo/Pages/Products/Index.cshtml.cs)
- [Pages/Products/Index.cshtml](../../src/Chapter01.RazorPagesDemo/Pages/Products/Index.cshtml)
- [Pages/Products/Create.cshtml.cs](../../src/Chapter01.RazorPagesDemo/Pages/Products/Create.cshtml.cs)

## ✅ خلاصه
- Model Binding داده‌ها را از Route، Query String و Form به PageModel منتقل می‌کند.
- `[BindProperty]` برای فرم‌های POST و `[BindProperty(SupportsGet = true)]` برای Query String در GET است.
- برای جلوگیری از Overposting از Input Model استفاده کنید.
