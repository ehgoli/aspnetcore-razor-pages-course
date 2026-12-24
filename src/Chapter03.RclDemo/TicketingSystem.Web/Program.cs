// ============================================================================
//  پروژه میزبان فصل سوم: TicketingSystem.Web
//  ---------------------------------------------------------------------------
//  همان پروژه تیکت فصل دوم است که حالا بخش‌های مشترک رابط کاربری (Layout،
//  Partialها، صفحات راهنما و فایل‌های Static) را از کتابخانه TicketingSystem.Rcl
//  دریافت می‌کند. تنها کار لازم برای فعال‌سازی کتابخانه:
//      builder.Services.AddTicketingSharedUi();
//  و ارجاع پروژه (ProjectReference) به TicketingSystem.Rcl.csproj
// ============================================================================

using System.Text.Encodings.Web;
using System.Text.Unicode;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.WebEncoders;
using TicketingSystem.Data;
using TicketingSystem.Filters;
using TicketingSystem.Rcl;
using TicketingSystem.Services;

var builder = WebApplication.CreateBuilder(args);

// نمایش مستقیم حروف فارسی در خروجی HTML (به‌جای کدهای &#x...;)
builder.Services.Configure<WebEncoderOptions>(options =>
{
    options.TextEncoderSettings = new TextEncoderSettings(UnicodeRanges.All);
});

// ---------------------------------------------------------------------------
// جلسه ۱ و ۱۲ فصل دوم: ثبت Razor Pages به همراه Conventionهای سراسری
// جلسه ۲ فصل سوم: ثبت سرویس‌ها و Conventionهای کتابخانه RCL
// ---------------------------------------------------------------------------
builder.Services
    .AddRazorPages(options =>
    {
        // همه صفحات زیر پوشه /Tickets نیازمند ورود کاربر هستند.
        options.Conventions.AuthorizeFolder("/Tickets");

        // همه صفحات /Account نیازمند ورود هستند، به‌جز Login و AccessDenied.
        options.Conventions.AuthorizeFolder("/Account");
        options.Conventions.AllowAnonymousToPage("/Account/Login");
        options.Conventions.AllowAnonymousToPage("/Account/AccessDenied");

        // افزودن فیلتر ثبت فعالیت به همه صفحات /Tickets از طریق Convention
        options.Conventions.AddFolderApplicationModelConvention("/Tickets", model =>
        {
            model.Filters.Add(new ServiceFilterAttribute(typeof(TicketActivityFilter)));
        });
    });

// فراخوانی Extension Method کتابخانه RCL:
//   - ثبت سرویس LibraryInfo
//   - افزودن مسیر سفارشی /faq برای صفحه /Help/Faq کتابخانه
builder.Services.AddTicketingSharedUi();

// ---------------------------------------------------------------------------
// EF Core + SQLite
// ---------------------------------------------------------------------------
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// سرویس کاربران نمونه و فیلتر فعالیت
builder.Services.AddSingleton<DemoUserStore>();
builder.Services.AddScoped<TicketActivityFilter>();

// ---------------------------------------------------------------------------
// احراز هویت با کوکی و مدیریت نقش‌ها
// ---------------------------------------------------------------------------
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.Cookie.Name = "TicketingSystem.Auth";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization();

var app = builder.Build();

// ساخت دیتابیس و درج داده‌های نمونه در اولین اجرا
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
    DbInitializer.Seed(db);
}

if (!app.Environment.IsDevelopment())
{
    // در محیط Production خطاهای مدیریت‌نشده با همان صفحه یکپارچه خطا نمایش داده می‌شوند.
    app.UseExceptionHandler("/Errors/StatusCode?code=500");
    app.UseHsts();
}

// صفحه سفارشی برای کدهای وضعیت (۴۰۴، ۴۰۳، ۴۰۰ و ...)
app.UseStatusCodePagesWithReExecute("/Errors/StatusCode", "?code={0}");

app.UseHttpsRedirection();

// جلسه ۵ فصل سوم: UseStaticFiles هم فایل‌های wwwroot پروژه میزبان و هم فایل‌های
// Static کتابخانه RCL را از مسیر /_content/{AssemblyName}/... سرو می‌کند.
app.UseStaticFiles();

app.UseRouting();

// ترتیب Authentication و Authorization مهم است
app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();

app.Run();
