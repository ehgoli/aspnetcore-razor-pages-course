# جلسه ۸: ثبت تیکت جدید با Input Model

## 🎯 هدف این جلسه
- ساخت فرم ثبت تیکت با مدل مخصوص فرم (`TicketInputModel`)
- جلوگیری از حمله Overposting
- مقداردهی فیلدهای سیستمی در سرور و نمایش پیام موفقیت با TempData

## 📚 ۱) چرا Input Model به‌جای موجودیت Ticket؟
اگر مستقیم `[BindProperty] public Ticket Ticket` را بایند کنیم، کاربر می‌تواند با دستکاری فرم فیلدهای اضافه مثل `Id`، `Status`، `CreatedBy` یا `CreatedAt` را هم بفرستد و مقداردهی کند (Overposting).

به همین دلیل یک مدل جدا فقط با فیلدهای مجاز فرم می‌سازیم:

`InputModels/TicketInputModel.cs`:
```csharp
public class TicketInputModel
{
    [Required(ErrorMessage = "عنوان تیکت را وارد کنید.")]
    [StringLength(120, MinimumLength = 5, ErrorMessage = "عنوان باید بین ۵ تا ۱۲۰ کاراکتر باشد.")]
    [Display(Name = "عنوان تیکت")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "شرح مشکل را وارد کنید.")]
    [StringLength(2000, MinimumLength = 10, ErrorMessage = "شرح مشکل باید بین ۱۰ تا ۲۰۰۰ کاراکتر باشد.")]
    [Display(Name = "شرح مشکل")]
    public string Description { get; set; } = string.Empty;

    [Display(Name = "دسته‌بندی")]
    public TicketCategory Category { get; set; } = TicketCategory.Technical;

    [Display(Name = "اولویت")]
    public TicketPriority Priority { get; set; } = TicketPriority.Medium;
}
```

## 📚 ۲) PageModel: `Pages/Tickets/Create.cshtml.cs`
```csharp
public class CreateModel : BasePageModel
{
    private readonly AppDbContext _db;
    public CreateModel(AppDbContext db) => _db = db;

    [BindProperty]
    public TicketInputModel Input { get; set; } = new();

    public void OnGet() { }    // نمایش فرم خالی

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();      // فرم با پیام‌های خطا دوباره نمایش داده می‌شود
        }

        var ticket = new Ticket
        {
            Title = Input.Title.Trim(),
            Description = Input.Description.Trim(),
            Category = Input.Category,
            Priority = Input.Priority,
            Status = TicketStatus.Open,       // مقدار سرور (از فرم گرفته نمی‌شود)
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now,
            CreatedBy = UserName,             // از Claim کاربر جاری
            CreatedByName = DisplayName
        };

        _db.Tickets.Add(ticket);
        await _db.SaveChangesAsync();

        TempData["Toast"] = $"تیکت «{ticket.Title}» با موفقیت ثبت شد. شماره پیگیری: {ticket.Id}";
        return RedirectToPage("Details", new { id = ticket.Id });   // الگوی PRG
    }
}
```

نکات:
- **`Status = TicketStatus.Open`** همیشه در سرور مقداردهی می‌شود؛ کاربر نمی‌تواند تیکت جدید را «بسته» یا «در حال بررسی» ثبت کند.
- **`CreatedBy = UserName`** از Claims کاربر واردشده می‌آید، نه از فرم؛ پس کسی نمی‌تواند تیکت به نام دیگری ثبت کند.
- **`RedirectToPage("Details", new { id = ticket.Id })`** بعد از ثبت، کاربر را به صفحه جزئیات همان تیکت می‌برد. TempData هم پیام موفقیت را به آن صفحه منتقل می‌کند.
- این صفحه خودش دسترسی خاصی ندارد؛ چون در `Program.cs` پوشه `/Tickets` با Convention به `AuthorizeFolder("/Tickets")` محدود شده است، کاربر مهمان به صفحه ورود هدایت می‌شود.

## 📚 ۳) View: `Pages/Tickets/Create.cshtml`
```cshtml
@page
@model TicketingSystem.Pages.Tickets.CreateModel

<form method="post">
    <div asp-validation-summary="ModelOnly" class="text-danger small mb-2"></div>

    <div class="mb-3">
        <label asp-for="Input.Title" class="form-label"></label>
        <input asp-for="Input.Title" class="form-control" />
        <span asp-validation-for="Input.Title" class="text-danger small"></span>
    </div>

    <div class="row">
        <div class="col-md-6 mb-3">
            <label asp-for="Input.Category" class="form-label"></label>
            <select asp-for="Input.Category" class="form-select">
                @foreach (var category in Enum.GetValues<TicketCategory>())
                {
                    <option value="@((int)category)">@category.ToPersian()</option>
                }
            </select>
        </div>
        <div class="col-md-6 mb-3">
            <label asp-for="Input.Priority" class="form-label"></label>
            <select asp-for="Input.Priority" class="form-select">
                @foreach (var priority in Enum.GetValues<TicketPriority>())
                {
                    <option value="@((int)priority)">@priority.ToPersian()</option>
                }
            </select>
        </div>
    </div>

    <div class="mb-3">
        <label asp-for="Input.Description" class="form-label"></label>
        <textarea asp-for="Input.Description" class="form-control" rows="6"></textarea>
        <span asp-validation-for="Input.Description" class="text-danger small"></span>
    </div>

    <button type="submit" class="btn btn-primary">ثبت تیکت</button>
</form>

@section Scripts {
    <partial name="_ValidationScriptsPartial" />
}
```
- `asp-for="Input.Title"` نام فیلد را `Input.Title` می‌سازد که با property `Input` در PageModel هم‌خوانی دارد.
- `_ValidationScriptsPartial` اسکریپت‌های jQuery Validation را بارگذاری می‌کند تا اعتبارسنجی سمت کاربر هم فعال شود.
- اعتبارسنجی سمت سرور (DataAnnotations + `ModelState.IsValid`) همیشه برقرار است و قابل دور زدن نیست.

## 🧪 قابل تست
- ارسال فرم خالی → نمایش خطاهای Required و بازگشت به فرم.
- عنوان ۳ حرفی → خطای طول حداقل ۵ کاراکتر.
- ارسال POST بدون توکن Anti-forgery → پاسخ 400.
- ارسال موفق → هدایت به `/Tickets/Details/{id}` با پیام موفقیت (TempData).
- تلاش برای ارسال فیلد اضافه `CreatedBy=admin` → نادیده گرفته می‌شود چون در `TicketInputModel` وجود ندارد.

## 📂 فایل‌های این جلسه
- [InputModels/TicketInputModel.cs](../../src/Chapter02.TicketingSystem/InputModels/TicketInputModel.cs)
- [Pages/Tickets/Create.cshtml](../../src/Chapter02.TicketingSystem/Pages/Tickets/Create.cshtml)
- [Pages/Tickets/Create.cshtml.cs](../../src/Chapter02.TicketingSystem/Pages/Tickets/Create.cshtml.cs)
- [Pages/Shared/_ValidationScriptsPartial.cshtml](../../src/Chapter02.TicketingSystem/Pages/Shared/_ValidationScriptsPartial.cshtml)

## ✅ خلاصه
- از Input Model استفاده کنید تا فقط فیلدهای مجاز از فرم خوانده شوند (جلوگیری از Overposting).
- فیلدهای سیستمی (وضعیت، ثبت‌کننده، تاریخ‌ها) را همیشه در سرور مقداردهی کنید.
- بعد از ثبت موفق، با PRG (Redirect) و TempData کاربر را به صفحه جزئیات ببرید.
