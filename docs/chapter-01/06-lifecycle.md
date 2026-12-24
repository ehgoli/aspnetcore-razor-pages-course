# جلسه ۶: چرخه حیات (Lifecycle) Razor Pages

## 🎯 هدف این جلسه
- فهمیدن ترتیب اجرای مراحل مختلف هنگام باز شدن یک صفحه
- دانستن اینکه Router، Model Binding، Validation، Filterها و Handler هر کدام کجا اجرا می‌شوند

## 📚 مراحل چرخه حیات به زبان ساده

وقتی مرورگر آدرسی را درخواست می‌کند:

۱. **Routing:** سیستم مسیریابی تشخیص می‌دهد این آدرس مربوط به کدام Page است.
   مثال: `/Products/Details/5` → صفحه `Pages/Products/Details.cshtml`

۲. **انتخاب Handler:** مشخص می‌شود کدام متد باید اجرا شود:
   - درخواست GET → `OnGet` یا `OnGetAsync`
   - درخواست POST → `OnPost` یا `OnPostAsync`
   - با نام Handler: `?handler=Delete` → `OnPostDelete` یا `OnPostDeleteAsync`

۳. **Model Binding:** مقادیر Route، Query String و فرم به پارامترها و properties علامت‌دار شده با `[BindProperty]` منتقل می‌شوند.

۴. **اعتبارسنجی (Validation):** قوانین DataAnnotations بررسی و نتیجه در `ModelState` ذخیره می‌شود.

۵. **Page Filterها:** مراحل سه‌گانه:
   - `OnPageHandlerSelected` (بعد از انتخاب Handler، قبل از Binding)
   - `OnPageHandlerExecuting` (بعد از Binding و Validation، قبل از Handler)
   - `OnPageHandlerExecuted` (بعد از اجرای Handler، قبل از رندر)

۶. **اجرای Handler:** مثلاً `OnGetAsync` یا `OnPostAsync`.

۷. **اجرای Result:** Handler یک `IActionResult` برمی‌گرداند:
   - `Page()` → رندر کردن فایل `.cshtml`
   - `RedirectToPage(...)` → هدایت به صفحه دیگر
   - `NotFound()` → پاسخ ۴۰۴
   - `Json(...)` → پاسخ JSON

۸. **رندر View:** فایل `.cshtml` با Layout و Partialها ترکیب و به مرورگر ارسال می‌شود.

## 💻 نمونه Handler در صفحه جزئیات محصول
```csharp
public async Task<IActionResult> OnGetAsync(int id)
{
    Product = await _db.Products.AsNoTracking()
        .FirstOrDefaultAsync(p => p.Id == id);

    if (Product is null)
    {
        return NotFound();   // نتیجه: ۴۰۴
    }

    return Page();           // نتیجه: رندر صفحه
}
```

## 📂 فایل‌های این جلسه
- [Pages/Products/Details.cshtml.cs](../../src/Chapter01.RazorPagesDemo/Pages/Products/Details.cshtml.cs)
- [Pages/HandlersDemo.cshtml.cs](../../src/Chapter01.RazorPagesDemo/Pages/HandlersDemo.cshtml.cs)
- [Pages/FiltersDemo.cshtml.cs](../../src/Chapter01.RazorPagesDemo/Pages/FiltersDemo.cshtml.cs)
- [Filters/PageAuditFilter.cs](../../src/Chapter01.RazorPagesDemo/Filters/PageAuditFilter.cs)

## ✅ خلاصه
- چرخه حیات: Routing → انتخاب Handler → Binding → Validation → Filterها → Handler → Result → رندر.
- درک این ترتیب برای دیباگ و نوشتن Filterهای درست بسیار مهم است.
