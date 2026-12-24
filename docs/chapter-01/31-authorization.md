# جلسه ۳۱: مدیریت دسترسی‌ها و محدودسازی دسترسی به صفحات و پوشه‌ها

## 🎯 هدف این جلسه
- پیاده‌سازی احراز هویت با Cookie
- محدود کردن صفحات و پوشه‌ها بر اساس ورود و نقش کاربر

## 📚 ۱) احراز هویت با کوکی در `Program.cs`
```csharp
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";           // کاربر واردنشده → صفحه ورود
        options.AccessDeniedPath = "/Account/AccessDenied"; // کاربر بدون نقش → ۴۰۳
        options.Cookie.Name = "RazorPagesDemo.Auth";
        options.ExpireTimeSpan = TimeSpan.FromHours(2);
        options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization();
```
و در Pipeline:
```csharp
app.UseAuthentication();   // تشخیص کاربر از روی کوکی
app.UseAuthorization();    // بررسی مجوز دسترسی
```

## 📚 ۲) کاربران نمونه و ورود
فایل `Services/DemoUserStore.cs` دو کاربر دارد (فقط برای آموزش؛ در پروژه واقعی از Identity استفاده کنید):

| نام کاربری | رمز عبور | نقش | نام نمایشی |
|---|---|---|---|
| `admin` | `Admin@123` | Admin | مدیر سایت |
| `user` | `User@123` | User | کاربر نمونه |

در `Pages/Account/Login.cshtml.cs` پس از بررسی نام کاربری و رمز، Claimها ساخته و کوکی ثبت می‌شود:
```csharp
var claims = new List<Claim>
{
    new(ClaimTypes.NameIdentifier, user.UserName),
    new(ClaimTypes.Name, user.DisplayName),
    new(ClaimTypes.Role, user.Role)
};

var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

await HttpContext.SignInAsync(
    CookieAuthenticationDefaults.AuthenticationScheme,
    new ClaimsPrincipal(identity),
    new AuthenticationProperties { IsPersistent = true });

// فقط به آدرس‌های داخلی سایت هدایت می‌شویم (جلوگیری از Open Redirect)
if (!string.IsNullOrEmpty(ReturnUrl) && Url.IsLocalUrl(ReturnUrl))
{
    return LocalRedirect(ReturnUrl);
}
return RedirectToPage("/Index");
```
خروج در `Pages/Account/Logout.cshtml.cs` فقط با POST انجام می‌شود:
```csharp
public async Task<IActionResult> OnPostAsync()
{
    await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    return RedirectToPage("/Index");
}
```

## 📚 ۳) محدود کردن دسترسی با Convention (متمرکز)
```csharp
options.Conventions.AuthorizeFolder("/Account");
options.Conventions.AllowAnonymousToPage("/Account/Login");
options.Conventions.AllowAnonymousToPage("/Account/Register");
options.Conventions.AllowAnonymousToPage("/Account/AccessDenied");

options.Conventions.AddFolderApplicationModelConvention("/Requests", model =>
{
    model.Filters.Add(new ServiceFilterAttribute(typeof(PageAuditFilter)));
    model.Filters.Add(new AuthorizeFilter());   // همه صفحات /Requests نیازمند ورود
});
```

## 📚 ۴) محدود کردن بر اساس نقش
روی صفحه پنل مدیریت (`Areas/Admin/Pages/Index.cshtml.cs`):
```csharp
[Authorize(Roles = "Admin")]
public class IndexModel : PageModel { ... }
```
- کاربر مهمان → هدایت به `/Account/Login?ReturnUrl=...`
- کاربر `user` (نقش User) → هدایت به `/Account/AccessDenied` با کد وضعیت **403**
- کاربر `admin` → مشاهده پنل (کد 200)

## 🧪 سناریوهای قابل تست
| کاربر | آدرس | نتیجه |
|---|---|---|
| مهمان | `/Requests/Index` | 302 → `/Account/Login?ReturnUrl=%2FRequests%2FIndex` |
| مهمان | `/Admin` | 302 → `/Account/Login?...` |
| `user` | `/Requests/Index` | 200 (فقط ورود کافی است) |
| `user` | `/Admin` | 302 → `/Account/AccessDenied` و صفحه نهایی 403 |
| `admin` | `/Admin` | 200 (پنل مدیریت) |

## 📂 فایل‌های این جلسه
- [Program.cs](../../src/Chapter01.RazorPagesDemo/Program.cs)
- [Services/DemoUserStore.cs](../../src/Chapter01.RazorPagesDemo/Services/DemoUserStore.cs)
- [Pages/Account/Login.cshtml](../../src/Chapter01.RazorPagesDemo/Pages/Account/Login.cshtml)
- [Pages/Account/Login.cshtml.cs](../../src/Chapter01.RazorPagesDemo/Pages/Account/Login.cshtml.cs)
- [Pages/Account/Logout.cshtml.cs](../../src/Chapter01.RazorPagesDemo/Pages/Account/Logout.cshtml.cs)
- [Pages/Account/AccessDenied.cshtml](../../src/Chapter01.RazorPagesDemo/Pages/Account/AccessDenied.cshtml)
- [Areas/Admin/Pages/Index.cshtml.cs](../../src/Chapter01.RazorPagesDemo/Areas/Admin/Pages/Index.cshtml.cs)

## ✅ خلاصه
- احراز هویت (کیست؟) با کوکی و Claimها انجام می‌شود؛ مجوزدهی (چه کاری مجاز است؟) با `[Authorize]` و Conventionها.
- `AuthorizeFolder` و `AllowAnonymousToPage` محدودیت‌ها را متمرکز مدیریت می‌کنند.
- `[Authorize(Roles = "Admin")]` دسترسی را به نقش خاص محدود می‌کند.
