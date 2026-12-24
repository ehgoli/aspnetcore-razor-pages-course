// ============================================================================
//  پروژه عملی فصل دوم: سیستم مدیریت تیکت (Ticketing System)
//  ---------------------------------------------------------------------------
//  این پروژه جمع‌بندی آموخته‌های فصل اول در قالب یک سناریوی واقعی است:
//  ثبت تیکت، پاسخ‌گویی، تغییر وضعیت، جست‌وجو، صفحه‌بندی، کنترل دسترسی،
//  Page Filter و صفحات خطای سفارشی.
// ============================================================================

using System.Text.Encodings.Web;
using System.Text.Unicode;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.WebEncoders;
using TicketingSystem.Data;
using TicketingSystem.Filters;
using TicketingSystem.Services;

var builder = WebApplication.CreateBuilder(args);

// نمایش مستقیم حروف فارسی در خروجی HTML (به‌جای کدهای &#x...;)
builder.Services.Configure<WebEncoderOptions>(options =>
{
    options.TextEncoderSettings = new TextEncoderSettings(UnicodeRanges.All);
});

// ---------------------------------------------------------------------------
// جلسه ۱ و ۱۲: ثبت Razor Pages به همراه Conventionهای سراسری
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

        // جلسه ۱۲: افزودن فیلتر ثبت فعالیت به همه صفحات /Tickets از طریق Convention
        // (بدون نوشتن Attribute روی تک‌تک صفحات)
        options.Conventions.AddFolderApplicationModelConvention("/Tickets", model =>
        {
            model.Filters.Add(new ServiceFilterAttribute(typeof(TicketActivityFilter)));
        });
    });

// ---------------------------------------------------------------------------
// جلسه ۲: EF Core + SQLite
// ---------------------------------------------------------------------------
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// سرویس کاربران نمونه (جلسه ۴) و فیلتر فعالیت (جلسه ۱۲)
builder.Services.AddSingleton<DemoUserStore>();
builder.Services.AddScoped<TicketActivityFilter>();

// ---------------------------------------------------------------------------
// جلسه ۴: احراز هویت با کوکی و مدیریت نقش‌ها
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

// ---------------------------------------------------------------------------
// جلسه ۲: ساخت دیتابیس و درج داده‌های نمونه در اولین اجرا
// ---------------------------------------------------------------------------
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
    DbInitializer.Seed(db);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

// جلسه ۱۲: صفحه سفارشی برای کدهای وضعیت (۴۰۴، ۴۰۳، ۴۰۰ و ...)
app.UseStatusCodePagesWithReExecute("/Errors/StatusCode", "?code={0}");

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

// ترتیب Authentication و Authorization مهم است (جلسه ۴)
app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();

app.Run();
