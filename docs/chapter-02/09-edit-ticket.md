# جلسه ۹: ویرایش تیکت و کنترل مالکیت

## 🎯 هدف این جلسه
- پیاده‌سازی فرم ویرایش تیکت با همان `TicketInputModel`
- اعمال قوانین مالکیت: چه کسی و چه زمانی می‌تواند ویرایش کند؟
- آشنایی با `Forbid()` و هدایت به صفحه AccessDenied

## 📚 ۱) قوانین ویرایش
| نقش کاربر | اجازه ویرایش |
|---|---|
| مدیر (`Admin`) | همه تیکت‌ها، در هر وضعیتی |
| کارشناس (`Agent`) | همه تیکت‌ها، در هر وضعیتی |
| کاربر عادی (`User`) | فقط تیکت‌های خودش، آن هم تا وقتی **بسته نشده** باشد |

این قانون در یک متد کمکی متمرکز شده است:
```csharp
private bool CanEdit(Ticket ticket)
{
    if (IsStaff)
    {
        return true;
    }

    return ticket.CreatedBy == UserName && ticket.Status != TicketStatus.Closed;
}
```

## 📚 ۲) PageModel: `Pages/Tickets/Edit.cshtml.cs`
مسیر صفحه `@page "{id:int}"` است؛ یعنی آدرس‌هایی مثل `/Tickets/Edit/3`.

```csharp
public class EditModel : BasePageModel
{
    private readonly AppDbContext _db;
    public EditModel(AppDbContext db) => _db = db;

    [BindProperty]
    public TicketInputModel Input { get; set; } = new();

    public Ticket Ticket { get; private set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var ticket = await _db.Tickets.FindAsync(id);
        if (ticket is null) return NotFound();

        if (!CanEdit(ticket)) return Forbid();   // → ۴۰۳ AccessDenied

        Ticket = ticket;
        Input = new TicketInputModel
        {
            Title = ticket.Title,
            Description = ticket.Description,
            Category = ticket.Category,
            Priority = ticket.Priority
        };

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var ticket = await _db.Tickets.FindAsync(id);
        if (ticket is null) return NotFound();

        if (!CanEdit(ticket)) return Forbid();

        Ticket = ticket;

        if (!ModelState.IsValid)
        {
            return Page();   // فرم با خطاها دوباره نمایش داده می‌شود
        }

        ticket.Title = Input.Title.Trim();
        ticket.Description = Input.Description.Trim();
        ticket.Category = Input.Category;
        ticket.Priority = Input.Priority;
        ticket.UpdatedAt = DateTime.Now;

        await _db.SaveChangesAsync();

        TempData["Toast"] = "تیکت با موفقیت ویرایش شد.";
        return RedirectToPage("Details", new { id = ticket.Id });
    }
}
```

### نکات مهم
- **GET** مقادیر فعلی تیکت را داخل `Input` کپی می‌کند تا فرم پر باشد.
- **POST** فقط فیلدهای مجاز (`Title`، `Description`، `Category`، `Priority`) را از `Input` روی رکورد دیتابیس اعمال می‌کند. `Status`، `CreatedBy`، `AssignedTo` و تاریخ ثبت از فرم تغییر نمی‌کنند.
- `CanEdit` هم در GET و هم در POST بررسی می‌شود! اگر فقط در GET بررسی شود، کاربر می‌تواند مستقیم درخواست POST بفرستد.
- `Forbid()` در Cookie Authentication کاربر را به `/Account/AccessDenied` هدایت می‌کند و آن صفحه هم کد وضعیت را `403` قرار می‌دهد (جلسه ۱۱).

## 📚 ۳) View: `Pages/Tickets/Edit.cshtml`
- عنوان صفحه: `ویرایش تیکت #@Model.Ticket.Id`
- فرم شامل `Title`، `Category`، `Priority`، `Description` با `asp-for` و `asp-validation-for` و اسکریپت‌های Validation.
- دکمه «ذخیره تغییرات» و لینک «انصراف» به صفحه جزئیات.
- اگر تیکت بسته باشد و کاربر عادی باشد (که البته به این صفحه نمی‌رسد چون `Forbid` شده)، پیام هشدار نمایش داده می‌شود.

## 📚 ۴) دکمه ویرایش در صفحه جزئیات
در `Pages/Tickets/Details.cshtml`:
```cshtml
@if (Model.CanEdit)
{
    <a class="btn btn-outline-primary btn-sm" asp-page="/Tickets/Edit" asp-route-id="@Model.Ticket.Id">✏️ ویرایش</a>
}
```
که `CanEdit` در `DetailsModel` چنین تعریف شده است:
```csharp
public bool CanEdit => Ticket is not null &&
    (IsStaff || (Ticket.CreatedBy == UserName && Ticket.Status != TicketStatus.Closed));
```

## 🧪 قابل تست
- کاربر `user` روی تیکت خودش (باز) → ویرایش موفق + پیام `Toast`.
- کاربر `user` روی تیکت کاربر دیگر (`reza`) → `403` (AccessDenied).
- کاربر `user` روی تیکت بسته‌شده خودش → `403`.
- کاربر `agent` → ویرایش هر تیکتی، حتی بسته‌شده.
- POST با عنوان خالی یا کوتاه → خطای اعتبارسنجی و بازگشت به فرم.
- تلاش برای ارسال POST مستقیم به تیکت دیگری بدون عبور از فرم → `403`.

## 📂 فایل‌های این جلسه
- [Pages/Tickets/Edit.cshtml](../../src/Chapter02.TicketingSystem/Pages/Tickets/Edit.cshtml)
- [Pages/Tickets/Edit.cshtml.cs](../../src/Chapter02.TicketingSystem/Pages/Tickets/Edit.cshtml.cs)
- [InputModels/TicketInputModel.cs](../../src/Chapter02.TicketingSystem/InputModels/TicketInputModel.cs)
- [Pages/Tickets/Details.cshtml.cs](../../src/Chapter02.TicketingSystem/Pages/Tickets/Details.cshtml.cs)

## ✅ خلاصه
- قوانین ویرایش را در یک متد (`CanEdit`) جمع کنید و در هر دو Handler GET و POST بررسی کنید.
- فقط فیلدهای مجاز را با Input Model به‌روزرسانی کنید؛ فیلدهای سیستمی از فرم خوانده نمی‌شوند.
- در صورت نداشتن اجازه، `Forbid()` برگردانید تا کاربر به صفحه ۴۰۳ برود.
