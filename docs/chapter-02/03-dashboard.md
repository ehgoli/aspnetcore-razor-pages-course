# جلسه ۳: داشبورد و کلاس پایه BasePageModel

## 🎯 هدف این جلسه
- ساخت داشبورد که بر اساس نقش کاربر آمار متفاوتی نشان می‌دهد
- آشنایی با کلاس پایه `BasePageModel` برای دسترسی راحت به اطلاعات کاربر

## 📚 ۱) چرا BasePageModel؟
در تقریباً همه صفحات پروژه به این اطلاعات نیاز داریم:
- نام کاربری کاربر جاری (برای بررسی اینکه تیکت مال خودش است یا نه)
- نام نمایشی کاربر (برای نمایش)
- نقش کاربر: مدیر است؟ کارشناس است؟ کاربر عادی است؟

به‌جای تکرار این کد در همه PageModelها، یک کلاس پایه می‌سازیم:

`Pages/BasePageModel.cs`:
```csharp
public abstract class BasePageModel : PageModel
{
    // نام کاربری از ClaimTypes.NameIdentifier
    protected string UserName => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

    // نام نمایشی از ClaimTypes.Name
    protected string DisplayName => User.Identity?.Name ?? string.Empty;

    protected bool IsAuthenticated => User.Identity?.IsAuthenticated == true;
    protected bool IsAdmin => User.IsInRole("Admin");
    protected bool IsAgent => User.IsInRole("Agent");

    // کارشناس یا مدیر: دسترسی کامل به همه تیکت‌ها
    protected bool IsStaff => IsAdmin || IsAgent;

    // نسخه عمومی برای استفاده در Viewها
    public bool IsStaffMember => IsStaff;
}
```
حالا کافی است همه PageModelها به‌جای `: PageModel` از `: BasePageModel` ارث‌بری کنند.

> نکته: در پروژه دمو `CreatedBy` نام کاربری (`user`) و `CreatedByName` نام نمایشی (`سارا محمدی`) را نگه می‌دارد. به همین دلیل `UserName` و `DisplayName` جدا هستند.

## 📚 ۲) داشبورد: `Pages/Index.cshtml.cs`

### برای مهمان
اگر کاربر وارد نشده باشد، فقط صفحه معرفی با دکمه ورود نمایش داده می‌شود:
```csharp
public async Task OnGetAsync()
{
    if (!IsAuthenticated)
    {
        return;   // بقیه مقادیر پیش‌فرض خالی می‌مانند
    }
    // ...
}
```

### محدودسازی بر اساس نقش
```csharp
var query = _db.Tickets.AsNoTracking().AsQueryable();

// کاربر عادی فقط تیکت‌های خودش را می‌بیند؛ کارشناس و مدیر همه را
if (!IsStaff)
{
    query = query.Where(t => t.CreatedBy == UserName);
}

TotalCount = await query.CountAsync();
OpenCount = await query.CountAsync(t => t.Status == TicketStatus.Open);
InProgressCount = await query.CountAsync(t =>
    t.Status == TicketStatus.InProgress || t.Status == TicketStatus.WaitingForUser);
ClosedCount = await query.CountAsync(t => t.Status == TicketStatus.Closed);

RecentTickets = await query
    .Include(t => t.Replies)
    .OrderByDescending(t => t.UpdatedAt)
    .Take(5)
    .ToListAsync();
```

نکات:
- `AsNoTracking()` چون فقط می‌خوانیم.
- `Include(t => t.Replies)` برای اینکه تعداد پاسخ‌های هر تیکت در داشبورد قابل نمایش باشد.
- ۵ تیکت آخر بر اساس `UpdatedAt` (آخرین به‌روزرسانی) مرتب می‌شوند.

## 📚 ۳) نمایش در View
در `Pages/Index.cshtml`:
- اگر `User.Identity?.IsAuthenticated != true` است، بخش معرفی و دکمه ورود نمایش داده می‌شود.
- در غیر این صورت کارت‌های آماری (کل، باز، در حال بررسی، بسته) و جدول ۵ تیکت آخر.
- برای نمایش وضعیت و اولویت از Partialهای `_StatusBadge` و `_PriorityBadge` استفاده شده است:
```cshtml
<td><partial name="_PriorityBadge" model="ticket.Priority" /></td>
<td><partial name="_StatusBadge" model="ticket.Status" /></td>
```

## 📂 فایل‌های این جلسه
- [Pages/BasePageModel.cs](../../src/Chapter02.TicketingSystem/Pages/BasePageModel.cs)
- [Pages/Index.cshtml](../../src/Chapter02.TicketingSystem/Pages/Index.cshtml)
- [Pages/Index.cshtml.cs](../../src/Chapter02.TicketingSystem/Pages/Index.cshtml.cs)
- [Pages/Shared/_StatusBadge.cshtml](../../src/Chapter02.TicketingSystem/Pages/Shared/_StatusBadge.cshtml)
- [Pages/Shared/_PriorityBadge.cshtml](../../src/Chapter02.TicketingSystem/Pages/Shared/_PriorityBadge.cshtml)

## ✅ خلاصه
- `BasePageModel` دسترسی به اطلاعات کاربر (نام، نقش، Staff بودن) را ساده و یکسان می‌کند.
- داشبورد برای مهمان معرفی، برای کاربر عادی آمار تیکت‌های خودش و برای کارشناس/مدیر آمار همه تیکت‌ها را نشان می‌دهد.
- Partialها نمایش Badgeهای وضعیت و اولویت را در همه صفحات یکسان می‌کنند.
