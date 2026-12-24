# جلسه ۷: جزئیات تیکت، مکاتبات و چند Handler در یک صفحه

## 🎯 هدف این جلسه
- نمایش اطلاعات کامل یک تیکت و پاسخ‌های آن
- کنترل دسترسی مالکیت تیکت
- مدیریت یادداشت‌های داخلی (فقط برای کارشناس و مدیر)
- استفاده از چند Handler در یک صفحه (`Reply` و `ChangeStatus`)

## 📚 ۱) دو Handler در یک PageModel
صفحه `Pages/Tickets/Details.cshtml` دو فرم دارد:
- فرم ثبت **پاسخ** → `asp-page-handler="Reply"` → متد `OnPostReplyAsync`
- فرم **تغییر وضعیت/ارجاع** → `asp-page-handler="ChangeStatus"` → متد `OnPostChangeStatusAsync`

مسیر صفحه: `@page "{id:int}"` → آدرس‌هایی مثل `/Tickets/Details/3`.

```csharp
[BindProperty]
public ReplyInputModel ReplyInput { get; set; } = new();

[TempData]
public string? Toast { get; set; }

public bool CanManage => IsStaff;
```

## 📚 ۲) نمایش و کنترل دسترسی در GET
```csharp
public async Task<IActionResult> OnGetAsync(int id)
{
    var ticket = await FindTicketAsync(id);
    if (ticket is null)
    {
        return NotFound();            // تیکت وجود ندارد → ۴۰۴
    }

    if (!CanView(ticket))
    {
        return Forbid();              // تیکت مال دیگری است → ۴۰۳
    }

    Ticket = ticket;
    VisibleReplies = BuildVisibleReplies(ticket);
    return Page();
}

private bool CanView(Ticket ticket)
    => IsStaff || ticket.CreatedBy == UserName;

private List<TicketReply> BuildVisibleReplies(Ticket ticket)
    => ticket.Replies
        .Where(r => IsStaff || !r.IsInternalNote)   // کاربر عادی یادداشت داخلی را نمی‌بیند
        .OrderBy(r => r.CreatedAt)
        .ToList();
```
نکته: فیلتر یادداشت‌های داخلی در **سرور** انجام می‌شود؛ یعنی متن آن‌ها حتی به HTML کاربر عادی هم ارسال نمی‌شود.

## 📚 ۳) Handler ثبت پاسخ: `OnPostReplyAsync`
```csharp
public async Task<IActionResult> OnPostReplyAsync(int id)
{
    var ticket = await FindTicketAsync(id);
    if (ticket is null) return NotFound();
    if (!CanView(ticket)) return Forbid();

    // کاربر عادی حتی اگر فیلد IsInternalNote را دستکاری کند، نمی‌تواند یادداشت داخلی بگذارد
    if (!IsStaff)
    {
        ReplyInput.IsInternalNote = false;
    }

    if (ticket.Status == TicketStatus.Closed)
    {
        ModelState.AddModelError(string.Empty,
            "این تیکت بسته شده است؛ برای ثبت پاسخ ابتدا وضعیت آن را تغییر دهید.");
    }

    if (!ModelState.IsValid)
    {
        Ticket = ticket;
        VisibleReplies = BuildVisibleReplies(ticket);
        return Page();
    }

    var reply = new TicketReply
    {
        TicketId = ticket.Id,
        Message = ReplyInput.Message.Trim(),
        Author = DisplayName,
        AuthorUserName = UserName,
        IsInternalNote = ReplyInput.IsInternalNote,
        CreatedAt = DateTime.Now
    };
    _db.TicketReplies.Add(reply);

    // به‌روزرسانی خودکار وضعیت بر اساس پاسخ‌دهنده
    if (IsStaff && !reply.IsInternalNote && ticket.Status == TicketStatus.Open)
    {
        ticket.Status = TicketStatus.InProgress;
    }
    else if (!IsStaff && ticket.Status == TicketStatus.WaitingForUser)
    {
        ticket.Status = TicketStatus.InProgress;
    }

    ticket.UpdatedAt = DateTime.Now;
    await _db.SaveChangesAsync();

    Toast = reply.IsInternalNote
        ? "یادداشت داخلی ثبت شد (برای کاربر عادی نمایش داده نمی‌شود)."
        : "پاسخ شما ثبت شد.";
    return RedirectToPage(new { id });
}
```

### قوانین کاری پیاده‌سازی‌شده
- **یادداشت داخلی**: فقط کارشناس/مدیر می‌تواند ثبت کند؛ اگر کاربر عادی فیلد را دستکاری کند، سرور آن را `false` می‌کند. یادداشت‌های داخلی برای کاربر عادی نمایش داده نمی‌شوند.
- **تیکت بسته**: امکان ثبت پاسخ جدید نیست.
- **وضعیت خودکار**: پاسخ کارشناس به تیکت `Open` آن را `InProgress` می‌کند؛ پاسخ کاربر به تیکت `WaitingForUser` هم آن را `InProgress` می‌کند.
- **PRG**: بعد از ثبت موفق، `RedirectToPage(new { id })` تا رفرش صفحه پاسخ تکراری نسازد.

## 📚 ۴) Handler تغییر وضعیت: `OnPostChangeStatusAsync`
فقط کارشناس و مدیر:
```csharp
public async Task<IActionResult> OnPostChangeStatusAsync(int id, TicketStatus status, string? assignedTo)
{
    var ticket = await FindTicketAsync(id);
    if (ticket is null) return NotFound();
    if (!CanView(ticket)) return Forbid();
    if (!IsStaff) return Forbid();          // کاربر عادی اجازه ندارد

    // صفحه چند فرم دارد! خطاهای اعتبارسنجی فرم «پاسخ» نباید روی این فرم اثر بگذارد.
    // چون پارامترهای این Handler قبلاً Binding شده‌اند، ModelState را پاک می‌کنیم.
    ModelState.Clear();

    if (!Enum.IsDefined(typeof(TicketStatus), status))
    {
        ModelState.AddModelError(string.Empty, "وضعیت انتخاب‌شده معتبر نیست.");
    }

    string? normalizedAssignee = string.IsNullOrWhiteSpace(assignedTo) ? null : assignedTo.Trim();
    if (normalizedAssignee is not null && normalizedAssignee is not ("agent" or "admin"))
    {
        ModelState.AddModelError(string.Empty, "کاربر ارجاع‌شونده معتبر نیست.");
    }

    if (!ModelState.IsValid)
    {
        Ticket = ticket;
        VisibleReplies = BuildVisibleReplies(ticket);
        return Page();
    }

    ticket.Status = status;
    ticket.AssignedTo = normalizedAssignee;
    ticket.UpdatedAt = DateTime.Now;
    await _db.SaveChangesAsync();

    Toast = "وضعیت و ارجاع تیکت به‌روزرسانی شد.";
    return RedirectToPage(new { id });
}
```

### ⚠️ نکته کلیدی: چند فرم در یک صفحه
همه `[BindProperty]`ها در **هر** درخواست POST اعتبارسنجی می‌شوند؛ حتی اگر فرم مربوط به آن‌ها ارسال نشده باشد. در این صفحه `ReplyInput.Message` با `[Required]` وجود دارد؛ وقتی فرم «تغییر وضعیت» ارسال می‌شود، `ReplyInput.Message` خالی است و خطای اعتبارسنجی می‌دهد. با `ModelState.Clear()` (بعد از Binding پارامترهای این Handler) این خطاهای بی‌ربط را دور می‌زنیم و اعتبارسنجی را خودمان انجام می‌دهیم. در View هم فقط خطاهای مربوط به هر فرم کنار همان فرم نمایش داده می‌شود:
```cshtml
<form method="post" asp-page-handler="Reply" asp-route-id="@Model.Ticket.Id">
    ...
    <textarea asp-for="ReplyInput.Message" class="form-control"></textarea>
    <span asp-validation-for="ReplyInput.Message" class="text-danger"></span>
    @if (Model.IsStaffMember)
    {
        <input asp-for="ReplyInput.IsInternalNote" type="checkbox" class="form-check-input" />
        <label asp-for="ReplyInput.IsInternalNote" class="form-check-label"></label>
    }
    <button type="submit" class="btn btn-primary">ارسال پاسخ</button>
</form>
```

## 📚 ۵) دکمه‌های شرطی در View
- دکمه **ویرایش**: `@if (Model.CanEdit)` → فقط کارشناس/مدیر یا صاحب تیکتِ بسته‌نشده.
- دکمه **حذف**: `@if (Model.IsStaffMember && User.IsInRole("Admin"))` → فقط مدیر.
- فرم **تغییر وضعیت و ارجاع**: فقط اگر `Model.IsStaffMember` باشد.
- لیست پاسخ‌ها با `@foreach (var reply in Model.VisibleReplies)` و نمایش برچسب «یادداشت داخلی» در صورت `reply.IsInternalNote` (که فقط Staff آن را می‌بیند).

## 📂 فایل‌های این جلسه
- [Pages/Tickets/Details.cshtml](../../src/Chapter02.TicketingSystem/Pages/Tickets/Details.cshtml)
- [Pages/Tickets/Details.cshtml.cs](../../src/Chapter02.TicketingSystem/Pages/Tickets/Details.cshtml.cs)
- [InputModels/ReplyInputModel.cs](../../src/Chapter02.TicketingSystem/InputModels/ReplyInputModel.cs)
- [Models/TicketModels.cs](../../src/Chapter02.TicketingSystem/Models/TicketModels.cs)

## ✅ خلاصه
- یک صفحه می‌تواند چند Handler داشته باشد و هر فرم با `asp-page-handler` Handler خودش را صدا می‌زند.
- کنترل دسترسی مالکیت در GET و POST باید سمت سرور بررسی شود.
- در صفحات چندفرمی، `ModelState` را مدیریت کنید تا خطاهای یک فرم روی فرم دیگر تأثیر نگذارد.
- یادداشت داخلی را هم در ثبت (سرور) و هم در نمایش (فیلتر سرور) برای کاربر عادی مسدود کنید.
