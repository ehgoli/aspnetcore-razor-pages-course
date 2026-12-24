# جلسه ۳۰: آشنایی با Page Conventionها و پیکربندی متمرکز Pageها

## 🎯 هدف این جلسه
- اعمال تنظیمات روی همه صفحات یا یک پوشه بدون تغییر تک‌تک فایل‌ها
- آشنایی با Conventionهای پرکاربرد در `AddRazorPages(options => ...)`

## 📚 Convention چیست؟
Convention (قرارداد) یعنی «قاعده‌ای که به‌صورت متمرکز روی چند صفحه اعمال می‌شود». به‌جای اینکه روی ۲۰ صفحه در یک پوشه Attribute بگذارید، یک بار در `Program.cs` قاعده را تعریف می‌کنید.

## 💻 Conventionهای استفاده‌شده در پروژه (`Program.cs`)
```csharp
builder.Services
    .AddRazorPages(options =>
    {
        // ۱) افزودن مسیر سفارشی به یک صفحه
        // صفحه About هم با /About و هم با /about-us باز می‌شود
        options.Conventions.AddPageRoute("/About", "about-us");

        // ۲) اعمال تنظیمات روی همه صفحات یک پوشه (و زیرپوشه‌هایش)
        options.Conventions.AddFolderApplicationModelConvention("/Requests", model =>
        {
            // فیلترها را به مدل صفحه اضافه می‌کنیم: همه صفحات /Requests
            // صاحب PageAuditFilter و اجبار به ورود کاربر می‌شوند
            model.Filters.Add(new ServiceFilterAttribute(typeof(PageAuditFilter)));
            model.Filters.Add(new AuthorizeFilter());
        });

        // ۳) محدود کردن کل یک پوشه به کاربران واردشده
        options.Conventions.AuthorizeFolder("/Account");

        // ۴) استثنا کردن صفحات خاص از محدودیت
        options.Conventions.AllowAnonymousToPage("/Account/Login");
        options.Conventions.AllowAnonymousToPage("/Account/Register");
        options.Conventions.AllowAnonymousToPage("/Account/AccessDenied");
    })
    .AddMvcOptions(options =>
    {
        // فیلتر سراسری برای همه صفحات
        options.Filters.Add<GlobalHeaderFilter>();
    });
```

## 📚 Conventionهای پرکاربرد دیگر

### `AddPageApplicationModelConvention`
برای پیکربندی یک صفحه خاص:
```csharp
options.Conventions.AddPageApplicationModelConvention("/Products/Index", model =>
{
    model.Filters.Add(new ServiceFilterAttribute(typeof(PageAuditFilter)));
});
```

### `AuthorizePage` / `AllowAnonymousToFolder`
```csharp
options.Conventions.AuthorizePage("/Admin/Secret");
options.Conventions.AllowAnonymousToFolder("/Public");
```

### ساخت Convention سفارشی
می‌توان با پیاده‌سازی اینترفیس‌هایی مثل `IPageRouteModelConvention` یا `IPageApplicationModelConvention` Convention دلخواه ساخت و با `options.Conventions.Add(...)` اضافه کرد:
```csharp
public class AddCustomHeaderConvention : IPageApplicationModelConvention
{
    public void Apply(PageApplicationModel model)
    {
        model.Filters.Add(new ServiceFilterAttribute(typeof(PageAuditFilter)));
    }
}

// در Program.cs:
options.Conventions.Add(new AddCustomHeaderConvention());
```

## 🧪 تست
- `/about-us` → همان صفحه `About` (کد ۲۰۰)
- `/Requests/Index` بدون ورود → هدایت به `/Account/Login?ReturnUrl=%2FRequests%2FIndex`
- `/Requests/Index` پس از ورود → هدر `X-Page-Audit: /Requests/Index:None`
- `/Account/Profile` بدون ورود → هدایت به صفحه ورود؛ ولی `/Account/Login` باز است

## 📂 فایل‌های این جلسه
- [Program.cs](../../src/Chapter01.RazorPagesDemo/Program.cs)
- [Pages/About.cshtml](../../src/Chapter01.RazorPagesDemo/Pages/About.cshtml)
- [Pages/Requests/Index.cshtml.cs](../../src/Chapter01.RazorPagesDemo/Pages/Requests/Index.cshtml.cs)
- [Pages/Account/Login.cshtml.cs](../../src/Chapter01.RazorPagesDemo/Pages/Account/Login.cshtml.cs)

## ✅ خلاصه
- Conventionها پیکربندی صفحات را متمرکز و تمیز می‌کنند.
- `AddPageRoute`، `AddFolderApplicationModelConvention`، `AuthorizeFolder` و `AllowAnonymousToPage` پرکاربردترین‌ها هستند.
- Convention در `Program.cs` و هم‌زمان با `AddRazorPages` تعریف می‌شود.
