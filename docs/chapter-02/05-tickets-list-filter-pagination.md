# جلسه ۵: فهرست تیکت‌ها؛ فیلتر، صفحه‌بندی و کنترل دسترسی

## 🎯 هدف این جلسه
- نمایش فهرست تیکت‌ها با EF Core
- فیلتر بر اساس وضعیت و اولویت
- صفحه‌بندی (Pagination) با `Skip` و `Take`
- محدود کردن تیکت‌های قابل مشاهده بر اساس نقش کاربر

## 📚 ۱) فیلترها از Query String
در `Pages/Tickets/Index.cshtml.cs`:
```csharp
private const int PageSize = 5;

[BindProperty(SupportsGet = true)]
public string? Search { get; set; }

[BindProperty(SupportsGet = true)]
public TicketStatus? Status { get; set; }

[BindProperty(SupportsGet = true)]
public TicketPriority? Priority { get; set; }

[BindProperty(SupportsGet = true)]
public int PageNumber { get; set; } = 1;
```
- `SupportsGet = true` یعنی این مقادیر از Query String هم خوانده می‌شوند (مثل `?Status=Open&Priority=High&PageNumber=2`).
- `Status` و `Priority` از نوع Nullable هستند تا «انتخاب‌نشده» (همه) هم معنا داشته باشد.

## 📚 ۲) ساخت Query مرحله‌به‌مرحله
```csharp
public async Task OnGetAsync()
{
    // ۱) شروع Query؛ همیشه AsNoTracking چون فقط می‌خوانیم
    var query = _db.Tickets.AsNoTracking().AsQueryable();

    // ۲) محدودسازی بر اساس نقش: کاربر عادی فقط تیکت‌های خودش
    if (!IsStaff)
    {
        query = query.Where(t => t.CreatedBy == UserName);
    }

    // ۳) جست‌وجو (جلسه ۶)

    // ۴) فیلتر وضعیت و اولویت
    if (Status.HasValue)
    {
        query = query.Where(t => t.Status == Status.Value);
    }

    if (Priority.HasValue)
    {
        query = query.Where(t => t.Priority == Priority.Value);
    }

    // ۵) تعداد کل و تعداد صفحات
    TotalCount = await query.CountAsync();
    TotalPages = (int)Math.Ceiling(TotalCount / (double)PageSize);

    // ۶) اصلاح شماره صفحه خارج از محدوده
    if (PageNumber < 1)
    {
        PageNumber = 1;
    }
    else if (TotalPages > 0 && PageNumber > TotalPages)
    {
        PageNumber = TotalPages;
    }

    // ۷) واکشی همان صفحه
    Tickets = await query
        .Include(t => t.Replies)
        .OrderByDescending(t => t.UpdatedAt)
        .Skip((PageNumber - 1) * PageSize)
        .Take(PageSize)
        .ToListAsync();
}
```

### نکات مهم
- **`Include(t => t.Replies)`** برای این است که در جدول بتوانیم تعداد پاسخ‌های هر تیکت را نشان دهیم (`ticket.Replies.Count`).
- **`Skip` و `Take`** فقط رکوردهای همان صفحه را از دیتابیس می‌خوانند؛ به‌جای خواندن همه رکوردها.
- **`TotalCount`** روی Query قبل از صفحه‌بندی حساب می‌شود تا تعداد کل نتایج درست باشد.
- ترتیب `OrderByDescending(t => t.UpdatedAt)` باعث می‌شود تیکت‌های تازه‌تر اول بیایند.

## 📚 ۳) کنترل دسترسی در سطح داده
نکته امنیتی مهم: محدودسازی «کاربر عادی فقط تیکت‌های خودش» در خود **Query** انجام می‌شود، نه فقط در View. پس حتی اگر کاربر آدرس `?PageNumber=2` یا فیلتری را دستکاری کند، هیچ‌وقت تیکت دیگران را نمی‌بیند.

- **کاربر عادی (`User`)** → فقط `CreatedBy == UserName`
- **کارشناس (`Agent`)** و **مدیر (`Admin`)** → همه تیکت‌ها (`IsStaff == true`)

## 📚 ۴) View: `Pages/Tickets/Index.cshtml`
- فرم فیلتر با **`method="get"`** تا فیلترها در Query String بمانند و قابل اشتراک‌گذاری باشند.
- انتخاب وضعیت و اولویت با حلقه روی مقادیر Enum نمایش داده می‌شود:
```cshtml
<select asp-for="Status" class="form-select">
    <option value="">همه وضعیت‌ها</option>
    @foreach (var status in Enum.GetValues<TicketStatus>())
    {
        <option value="@((int)status)">@status.ToPersian()</option>
    }
</select>
```
- نمایش تعداد نتایج: `تعداد نتایج: <strong>@Model.TotalCount</strong>`.
- لینک صفحه‌بندی با حفظ فیلترهای فعلی:
```cshtml
<a asp-page="Index"
   asp-route-Search="@Model.Search"
   asp-route-Status="@Model.Status"
   asp-route-Priority="@Model.Priority"
   asp-route-PageNumber="@(Model.PageNumber - 1)">قبلی</a>
```
- برای هر تیکت لینک جزئیات با `asp-page="/Tickets/Details" asp-route-id="@ticket.Id"`.
- Badgeهای وضعیت و اولویت با Partial نمایش داده می‌شوند.

## 🧪 قابل تست
- ورود با `user` → فقط ۳ تیکت خودش (در ۱ صفحه) را می‌بیند.
- ورود با `agent` → ۷ تیکت همه کاربران را می‌بیند؛ با `PageSize=5` در ۲ صفحه.
- `?Status=Closed` یا `?Priority=High` → فقط تیکت‌های مطابق.
- `?PageNumber=99` → به آخرین صفحه معتبر اصلاح می‌شود.
- `?PageNumber=-3` → صفحه ۱ نمایش داده می‌شود.

## 📂 فایل‌های این جلسه
- [Pages/Tickets/Index.cshtml](../../src/Chapter02.TicketingSystem/Pages/Tickets/Index.cshtml)
- [Pages/Tickets/Index.cshtml.cs](../../src/Chapter02.TicketingSystem/Pages/Tickets/Index.cshtml.cs)
- [Pages/BasePageModel.cs](../../src/Chapter02.TicketingSystem/Pages/BasePageModel.cs)
- [Pages/Shared/_StatusBadge.cshtml](../../src/Chapter02.TicketingSystem/Pages/Shared/_StatusBadge.cshtml)

## ✅ خلاصه
- فیلترها با `[BindProperty(SupportsGet = true)]` از Query String خوانده می‌شوند.
- صفحه‌بندی با `Skip/Take` و محاسبه `TotalPages` انجام می‌شود.
- محدودسازی تیکت‌ها بر اساس نقش باید در Query-Level انجام شود تا امن باشد.
