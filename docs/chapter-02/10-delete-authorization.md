# جلسه ۱۰: حذف تیکت و کنترل دسترسی مبتنی بر نقش

## 🎯 هدف این جلسه
- پیاده‌سازی حذف دو مرحله‌ای (تأیید → حذف)
- محدود کردن حذف فقط به نقش `Admin` با `[Authorize(Roles = "Admin")]`
- بررسی حذف آبشاری (Cascade) پاسخ‌های تیکت

## 📚 ۱) حذف فقط برای مدیر
روی کلاس PageModel صفحه حذف این Attribute قرار دارد:
```csharp
[Authorize(Roles = "Admin")]
public class DeleteModel : BasePageModel
{
    // ...
}
```
نتیجه:
- مهمان → هدایت به `/Account/Login?ReturnUrl=/Tickets/Delete/1`
- کاربر عادی (`User`) یا کارشناس (`Agent`) → هدایت به `/Account/AccessDenied` با کد وضعیت **403**
- مدیر (`Admin`) → اجازه ورود به صفحه

توجه: `[Authorize]` روی PageModel **همه Handlerها** (GET و POST) را محافظت می‌کند.

## 📚 ۲) الگوی دو مرحله‌ای حذف
مسیر صفحه: `@page "{id:int}"` → `/Tickets/Delete/1`

### مرحله ۱: GET — نمایش صفحه تأیید (هیچ چیزی حذف نمی‌شود)
```csharp
public Ticket Ticket { get; private set; } = default!;
public int ReplyCount { get; private set; }

public async Task<IActionResult> OnGetAsync(int id)
{
    var ticket = await _db.Tickets
        .Include(t => t.Replies)     // برای شمردن پاسخ‌ها
        .AsNoTracking()
        .FirstOrDefaultAsync(t => t.Id == id);

    if (ticket is null)
    {
        return NotFound();           // → صفحه ۴۰۴ سفارشی
    }

    Ticket = ticket;
    ReplyCount = ticket.Replies.Count;
    return Page();
}
```

### مرحله ۲: POST — حذف واقعی بعد از تأیید کاربر
```csharp
public async Task<IActionResult> OnPostAsync(int id)
{
    var ticket = await _db.Tickets.FindAsync(id);
    if (ticket is null)
    {
        return NotFound();
    }

    _db.Tickets.Remove(ticket);
    await _db.SaveChangesAsync();

    TempData["Toast"] = $"تیکت «{ticket.Title}» حذف شد.";
    return RedirectToPage("Index");
}
```

## 📚 ۳) View: `Pages/Tickets/Delete.cshtml`
- کارت قرمز رنگ با عنوان «تأیید حذف تیکت (فقط مدیر سیستم)».
- جدول خلاصه اطلاعات تیکت: شماره، عنوان، ثبت‌کننده، وضعیت (با Partial `_StatusBadge`) و تعداد پاسخ‌ها با یادآوری «همراه با تیکت حذف می‌شوند».
- فرم حذف:
```cshtml
<form method="post" class="d-flex gap-2">
    <button type="submit" class="btn btn-danger">بله، حذف کن</button>
    <a class="btn btn-outline-secondary" asp-page="/Tickets/Details" asp-route-id="@Model.Ticket.Id">انصراف</a>
</form>
```
- چون فرم `method="post"` است، Tag Helper فرم به‌صورت خودکار توکن Anti-forgery را داخل آن قرار می‌دهد؛ POST بدون توکن معتبر با خطای 400 رد می‌شود.

## 📚 ۴) حذف آبشاری پاسخ‌ها (Cascade Delete)
در `Data/AppDbContext.cs` رابطه تیکت و پاسخ‌ها با `OnDelete(DeleteBehavior.Cascade)` تنظیم شده است:
```csharp
modelBuilder.Entity<Ticket>()
    .HasMany(t => t.Replies)
    .WithOne(r => r.Ticket)
    .HasForeignKey(r => r.TicketId)
    .OnDelete(DeleteBehavior.Cascade);
```
پس وقتی `_db.Tickets.Remove(ticket)` را صدا می‌زنیم، رکوردهای `TicketReply` مرتبط هم از دیتابیس پاک می‌شوند و رکورد «یتیم» باقی نمی‌ماند.

## 🧪 قابل تست
| کاربر | عملیات | نتیجه |
|---|---|---|
| مهمان | `GET /Tickets/Delete/1` | 302 → صفحه ورود |
| `user` | `GET /Tickets/Delete/1` | 403 (AccessDenied) |
| `agent` | `POST /Tickets/Delete/1` | 403 (AccessDenied) |
| `admin` | `GET /Tickets/Delete/1` | 200 + صفحه تأیید |
| `admin` | `POST /Tickets/Delete/1` | 302 → `/Tickets` + پیام موفقیت |
| `admin` | `GET /Tickets/Details/1` بعد از حذف | 404 با صفحه سفارشی |
| هر کاربر | `POST /Tickets/Delete/2` بدون توکن | 400 |

## 📚 چرا حذف دو مرحله‌ای؟
- کاربر قبل از حذف، اطلاعات تیکت و تعداد پاسخ‌ها را می‌بیند و اشتباهی حذف نمی‌کند.
- حذف فقط با POST انجام می‌شود؛ پس با یک لینک یا `<img src="...">` در سایت دیگر قابل اجرا نیست (CSRF).

## 📂 فایل‌های این جلسه
- [Pages/Tickets/Delete.cshtml](../../src/Chapter02.TicketingSystem/Pages/Tickets/Delete.cshtml)
- [Pages/Tickets/Delete.cshtml.cs](../../src/Chapter02.TicketingSystem/Pages/Tickets/Delete.cshtml.cs)
- [Data/AppDbContext.cs](../../src/Chapter02.TicketingSystem/Data/AppDbContext.cs)
- [Pages/Tickets/Details.cshtml](../../src/Chapter02.TicketingSystem/Pages/Tickets/Details.cshtml)

## ✅ خلاصه
- `[Authorize(Roles = "Admin")]` دسترسی به کل صفحه (GET و POST) را فقط برای مدیر باز می‌کند.
- حذف همیشه باید دو مرحله‌ای و با POST باشد.
- Cascade Delete پاسخ‌های تیکت را هم همراه تیکت حذف می‌کند.
