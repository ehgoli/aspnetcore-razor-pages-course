# جلسه ۶: جست‌وجو با Query String و Model Binding

## 🎯 هدف این جلسه
- پیاده‌سازی جست‌وجوی متنی در عنوان و توضیحات تیکت‌ها
- جست‌وجو با شماره تیکت
- ترکیب جست‌وجو با فیلترها و صفحه‌بندی

## 📚 ۱) فرم جست‌وجو در `Pages/Tickets/Index.cshtml`
```cshtml
<form method="get" class="row g-2 align-items-end">
    <div class="col-lg-4 col-md-6">
        <label asp-for="Search" class="form-label small"></label>
        <input asp-for="Search" class="form-control" placeholder="عنوان، توضیح یا شماره تیکت..." />
    </div>
    <div class="col-lg-3 col-md-6">
        <label asp-for="Status" class="form-label small"></label>
        <select asp-for="Status" class="form-select">
            <option value="">همه وضعیت‌ها</option>
            @foreach (var status in Enum.GetValues<TicketStatus>())
            {
                <option value="@((int)status)">@status.ToPersian()</option>
            }
        </select>
    </div>
    <div class="col-lg-3 col-md-6">
        <label asp-for="Priority" class="form-label small"></label>
        <select asp-for="Priority" class="form-select">
            <option value="">همه اولویت‌ها</option>
            @foreach (var priority in Enum.GetValues<TicketPriority>())
            {
                <option value="@((int)priority)">@priority.ToPersian()</option>
            }
        </select>
    </div>
    <div class="col-lg-2 col-md-6 d-flex gap-2">
        <button type="submit" class="btn btn-primary flex-grow-1">جست‌وجو</button>
        <a class="btn btn-outline-secondary" asp-page="/Tickets/Index" title="حذف فیلترها">↺</a>
    </div>
</form>
```

نکات:
- **`method="get"`**: فیلترها و جست‌وجو در آدرس قرار می‌گیرند:
  `/Tickets?Search=فاکتور&Status=WaitingForUser&Priority=Medium`
- Tag Helper `asp-for` مقدار فعلی (`Model.Search` و ...) را در فرم نگه می‌دارد؛ پس بعد از جست‌وجو، متن جست‌وجو پاک نمی‌شود.
- لینک «پاک کردن» به `/Tickets` بدون Query String می‌رود.

## 📚 ۲) منطق جست‌وجو در PageModel
```csharp
if (!string.IsNullOrWhiteSpace(Search))
{
    var term = Search.Trim();

    if (int.TryParse(term, out var ticketId))
    {
        // اگر کاربر عدد وارد کرده، هم شماره تیکت و هم متن را جست‌وجو می‌کنیم
        query = query.Where(t =>
            t.Id == ticketId ||
            t.Title.Contains(term) ||
            t.Description.Contains(term));
    }
    else
    {
        query = query.Where(t =>
            t.Title.Contains(term) ||
            t.Description.Contains(term));
    }
}
```

### توضیح
- اگر ورودی عدد باشد (مثلاً `3`)، علاوه بر جست‌وجو در متن، تیکتی که `Id == 3` است هم پیدا می‌شود.
- اگر ورودی غیرعددی باشد (`فاکتور`)، فقط در `Title` و `Description` جست‌وجو می‌شود.
- `Contains` در EF Core به `LIKE '%term%'` ترجمه می‌شود و در خود دیتابیس اجرا می‌شود.
- `Trim()` فاصله‌های اضافه ابتدا و انتها را حذف می‌کند.

## 📚 ۳) ترکیب با فیلتر و صفحه‌بندی و نقش
ترتیب اعمال شرط‌ها در `OnGetAsync` مهم است:

```csharp
var query = _db.Tickets.AsNoTracking().AsQueryable();

// ۱) نقش کاربر (همیشه اول؛ برای امنیت)
if (!IsStaff)
{
    query = query.Where(t => t.CreatedBy == UserName);
}

// ۲) جست‌وجو
if (!string.IsNullOrWhiteSpace(Search)) { /* ... */ }

// ۳) فیلتر وضعیت و اولویت
if (Status.HasValue) query = query.Where(t => t.Status == Status.Value);
if (Priority.HasValue) query = query.Where(t => t.Priority == Priority.Value);

// ۴) شمارش و صفحه‌بندی
```

همه شرط‌ها روی یک `IQueryable` جمع می‌شوند و EF Core در نهایت **یک دستور SQL** با `WHERE` و `ORDER BY` و `LIMIT/OFFSET` می‌سازد.

> ⚠️ نکته امنیتی: محدودسازی نقش قبل از هر چیزی اعمال می‌شود؛ پس کاربر عادی حتی با جست‌وجوی عنوان تیکت دیگران هم نمی‌تواند آن را ببیند.

## 📚 ۴) حفظ فیلترها در لینک صفحه‌بندی
در View، لینک صفحه بعد/قبل باید همه فیلترها را همراه داشته باشد:
```cshtml
<a asp-page="Index"
   asp-route-Search="@Model.Search"
   asp-route-Status="@Model.Status"
   asp-route-Priority="@Model.Priority"
   asp-route-PageNumber="@(Model.PageNumber + 1)">بعدی</a>
```
اگر این مقادیر را ندهیم، با رفتن به صفحه ۲ جست‌وجو از دست می‌رود.

## 🧪 قابل تست
- `/Tickets?Search=فاکتور` (با کاربر `user`) → فقط تیکت مرتبط با فاکتور.
- `/Tickets?Search=2` → تیکت شماره ۲ و هر تیکتی که عدد ۲ در متنش باشد.
- `/Tickets?Status=Open&Priority=High` → ترکیب فیلترها.
- `/Tickets?Search=...&PageNumber=2` → حفظ جست‌وجو در صفحه دوم.

## 📂 فایل‌های این جلسه
- [Pages/Tickets/Index.cshtml](../../src/Chapter02.TicketingSystem/Pages/Tickets/Index.cshtml)
- [Pages/Tickets/Index.cshtml.cs](../../src/Chapter02.TicketingSystem/Pages/Tickets/Index.cshtml.cs)

## ✅ خلاصه
- فرم جست‌وجو باید `method="get"` باشد و مقادیر با `SupportsGet = true` بایند شوند.
- جست‌وجوی متنی با `Contains` انجام می‌شود و در صورت عددی بودن، شماره تیکت هم بررسی می‌شود.
- شرط‌ها را روی یک `IQueryable` بسازید و فیلترها را در لینک‌های صفحه‌بندی حفظ کنید.
