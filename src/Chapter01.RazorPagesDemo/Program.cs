// ============================================================================
//  پروژه دموی فصل اول دوره «Razor Pages در ASP.NET Core»
//  ---------------------------------------------------------------------------
//  این فایل نقطه شروع برنامه است و تقریباً همه سرویس‌ها و میان‌افزارهای
//  مورد استفاده در ۳۲ جلسه فصل اول را با کامنت فارسی نشان می‌دهد.
//  در هر بخش، شماره جلسه مربوطه ذکر شده تا پیدا کردن کد راحت‌تر باشد.
// ============================================================================

using System.Text.Encodings.Web;
using System.Text.Unicode;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.WebEncoders;
using RazorPagesDemo.Data;
using RazorPagesDemo.Filters;
using RazorPagesDemo.Services;

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------------------------
// ۰) نمایش مستقیم حروف فارسی در خروجی HTML
// ---------------------------------------------------------------------------
// به‌صورت پیش‌فرض، Razor کاراکترهای غیرانگلیسی (مثل فارسی) را به کدهای
// HTML مثل &#x633; تبدیل می‌کند. با تنظیم زیر، متن فارسی خوانا در HTML می‌ماند.
builder.Services.Configure<WebEncoderOptions>(options =>
{
    options.TextEncoderSettings = new TextEncoderSettings(UnicodeRanges.All);
});

// ---------------------------------------------------------------------------
// ۱) ثبت سرویس‌های Razor Pages (جلسات ۳ و ۴)
// ---------------------------------------------------------------------------
// AddRazorPages سرویس‌های لازم برای Pages و PageModel را ثبت می‌کند.
// ورودی options برای تعریف «قراردادها» (Convention) استفاده شده است (جلسه ۳۰).
builder.Services
    .AddRazorPages(options =>
    {
        // جلسه ۳۰: افزودن یک مسیر سفارشی برای صفحه About
        // صفحه Pages/About.cshtml علاوه بر /About با آدرس /about-us هم در دسترس است.
        options.Conventions.AddPageRoute("/About", "about-us");

        // جلسات ۲۹ و ۳۰: اعمال تنظیمات روی همه صفحات یک پوشه، بدون نوشتن Attribute
        // در تک‌تک صفحات. اینجا پوشه Pages/Requests را پیکربندی می‌کنیم.
        options.Conventions.AddFolderApplicationModelConvention("/Requests", model =>
        {
            // فیلتر PageAuditFilter روی همه صفحات این پوشه اجرا می‌شود (جلسه ۲۸ و ۲۹).
            model.Filters.Add(new ServiceFilterAttribute(typeof(PageAuditFilter)));
            // همه صفحات این پوشه نیازمند ورود کاربر هستند (جلسه ۳۱).
            model.Filters.Add(new AuthorizeFilter());
        });

        // جلسه ۳۱: محدود کردن کل پوشه /Account به کاربران وارد‌شده
        options.Conventions.AuthorizeFolder("/Account");

        // اما صفحات Login، Register و AccessDenied باید برای همه باز باشند.
        options.Conventions.AllowAnonymousToPage("/Account/Login");
        options.Conventions.AllowAnonymousToPage("/Account/Register");
        options.Conventions.AllowAnonymousToPage("/Account/AccessDenied");
    })
    // جلسات ۲۷ تا ۲۹: ثبت یک Page Filter سراسری (Global Filter)
    // این فیلتر روی «همه» صفحات سایت اجرا می‌شود و یک هدر به پاسخ اضافه می‌کند.
    .AddMvcOptions(options =>
    {
        options.Filters.Add<GlobalHeaderFilter>();
    });

// ---------------------------------------------------------------------------
// ۲) MVC در کنار Razor Pages (جلسه ۷)
// ---------------------------------------------------------------------------
// برای اینکه یک Controller نمونه (StatusController) هم در کنار صفحات داشته باشیم.
builder.Services.AddControllersWithViews();

// ---------------------------------------------------------------------------
// ۳) EF Core + SQLite (جلسه ۲۰)
// ---------------------------------------------------------------------------
// ConnectionString در فایل appsettings.json تعریف شده است.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// ---------------------------------------------------------------------------
// ۴) سرویس‌های اختصاصی این پروژه دمو
// ---------------------------------------------------------------------------
// DemoUserStore: کاربران نمونه برای بخش احراز هویت (جلسه ۳۱) و PageRemote (جلسه ۱۸)
builder.Services.AddSingleton<DemoUserStore>();

// PageAuditFilter با DI ساخته می‌شود تا ILogger به آن تزریق شود (جلسه ۲۸).
builder.Services.AddScoped<PageAuditFilter>();

// ---------------------------------------------------------------------------
// ۵) احراز هویت و مجوزدهی با کوکی (جلسه ۳۱)
// ---------------------------------------------------------------------------
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        // اگر کاربر وارد نشده باشد به این مسیر هدایت می‌شود.
        options.LoginPath = "/Account/Login";
        // اگر کاربر وارد شده باشد ولی مجوز نداشته باشد (403) به این مسیر می‌رود.
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.Cookie.Name = "RazorPagesDemo.Auth";
        options.ExpireTimeSpan = TimeSpan.FromHours(2);
        options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization();

var app = builder.Build();

// ---------------------------------------------------------------------------
// ساخت دیتابیس SQLite و درج داده‌های اولیه در اولین اجرا (جلسه ۲۰)
// ---------------------------------------------------------------------------
// در پروژه‌های واقعی بهتر است از Migrations استفاده شود؛ برای سادگی این دمو
// از EnsureCreated استفاده کرده‌ایم.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
    DbInitializer.Seed(db);
}

// ---------------------------------------------------------------------------
// خط لوله پردازش درخواست‌ها (Middleware Pipeline)
// ---------------------------------------------------------------------------
if (!app.Environment.IsDevelopment())
{
    // جلسه ۲۲: در محیط Production خطاهای پیش‌بینی‌نشده به صفحه /Error هدایت می‌شوند.
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

// جلسه ۲۲ و ۳۲: برای کدهای وضعیت (۴۰۴، ۴۰۳، ۴۰۰ و ...) صفحه مناسب نمایش داده می‌شود.
// middleware وضعیت اصلی را حفظ می‌کند و صفحه /Errors/StatusCode را دوباره اجرا می‌کند.
app.UseStatusCodePagesWithReExecute("/Errors/StatusCode", "?code={0}");

app.UseHttpsRedirection();

// سرویس‌دهی فایل‌های استاتیک پوشه wwwroot (جلسه ۳)
app.UseStaticFiles();

app.UseRouting();

// ترتیب این دو میان‌افزار مهم است: اول Authentication، سپس Authorization (جلسه ۳۱)
app.UseAuthentication();
app.UseAuthorization();

// جلسه ۷: مسیرهای MVC در کنار Razor Pages
// مثال: /mvc/status  →  StatusController.Index
// مثال: /mvc/status/details/5  →  StatusController.Details(id = 5)
app.MapControllerRoute(
    name: "mvc",
    pattern: "mvc/{controller=Status}/{action=Index}/{id?}");

// جلسه ۳ و ۴: فعال‌سازی مسیرهای Razor Pages
app.MapRazorPages();

app.Run();
