# جلسه ۴: احراز هویت، ورود و مدیریت نقش‌ها

## 🎯 هدف این جلسه
- پیاده‌سازی ورود با **Cookie Authentication**
- ساخت Claimها برای نام کاربری، نام نمایشی و نقش
- محدود کردن صفحات با Convention و `[Authorize]`

## 📚 ۱) کاربران نمونه: `Services/DemoUserStore.cs`
```csharp
public record DemoUser(string UserName, string Password, string DisplayName, string Role);

public class DemoUserStore
{
    private static readonly DemoUser[] Users =
    [
        new("admin", "Admin@123", "مدیر سیستم", "Admin"),
        new("agent", "Agent@123", "کارشناس پشتیبانی", "Agent"),
        new("user", "User@123", "سارا محمدی", "User"),
        new("reza", "Reza@123", "رضا احمدی", "User")
    ];

    public DemoUser? Validate(string userName, string password)
    {
        return Users.FirstOrDefault(u =>
            string.Equals(u.UserName, userName.Trim(), StringComparison.OrdinalIgnoreCase) &&
            u.Password == password);
    }
}
```
در `Program.cs` به‌صورت Singleton ثبت می‌شود: `builder.Services.AddSingleton<DemoUserStore>();`

> ⚠️ رمزها اینجا ساده و بدون هش ذخیره می‌شوند چون فقط دموی آموزشی هستند. در پروژه واقعی از ASP.NET Core Identity استفاده کنید.

## 📚 ۲) تنظیمات احراز هویت در `Program.cs`
```csharp
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";               // کاربر واردنشده
        options.AccessDeniedPath = "/Account/AccessDenied"; // کاربر بدون نقش لازم
        options.Cookie.Name = "TicketingSystem.Auth";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization();
```
ترتیب Middlewareها مهم است:
```csharp
app.UseAuthentication();   // کیست؟ (خواندن کوکی و ساخت User)
app.UseAuthorization();    // چه کاری مجاز است؟
app.MapRazorPages();
```

## 📚 ۳) صفحه ورود: `Pages/Account/Login.cshtml.cs`
```csharp
[BindProperty]
public LoginInputModel Input { get; set; } = new();

[BindProperty(SupportsGet = true)]
public string? ReturnUrl { get; set; }

public IActionResult OnGet()
{
    if (User.Identity?.IsAuthenticated == true)
    {
        return RedirectToPage("/Index");
    }
    return Page();
}

public async Task<IActionResult> OnPostAsync()
{
    if (!ModelState.IsValid) return Page();

    var user = _users.Validate(Input.UserName, Input.Password);
    if (user is null)
    {
        // پیام خطای عمومی؛ مشخص نمی‌کنیم کدام فیلد اشتباه است (امنیت)
        ModelState.AddModelError(string.Empty, "نام کاربری یا رمز عبور اشتباه است.");
        return Page();
    }

    var claims = new List<Claim>
    {
        new(ClaimTypes.NameIdentifier, user.UserName),
        new(ClaimTypes.Name, user.DisplayName),
        new(ClaimTypes.Role, user.Role)
    };

    var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
    var principal = new ClaimsPrincipal(identity);

    await HttpContext.SignInAsync(
        CookieAuthenticationDefaults.AuthenticationScheme,
        principal,
        new AuthenticationProperties { IsPersistent = Input.RememberMe });

    TempData["Toast"] = $"خوش آمدید، {user.DisplayName}!";

    // جلوگیری از Open Redirect: فقط آدرس‌های محلی سایت
    if (!string.IsNullOrEmpty(ReturnUrl) && Url.IsLocalUrl(ReturnUrl))
    {
        return LocalRedirect(ReturnUrl);
    }
    return RedirectToPage("/Index");
}
```

- `ReturnUrl` وقتی پر می‌شود که کاربر بدون ورود سراغ صفحه محافظت‌شده رفته باشد.
- `Url.IsLocalUrl` جلوی حمله Open Redirect را می‌گیرد (کاربر نمی‌تواند ما را به سایت دیگری هدایت کند).
- خروج در `Pages/Account/Logout.cshtml.cs` فقط با **POST** انجام می‌شود:
```csharp
public async Task<IActionResult> OnPostAsync()
{
    await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    return RedirectToPage("/Index");
}
```

## 📚 ۴) محدود کردن صفحات با Convention
در `Program.cs`:
```csharp
builder.Services.AddRazorPages(options =>
{
    // همه صفحات /Tickets نیازمند ورود
    options.Conventions.AuthorizeFolder("/Tickets");

    // همه صفحات /Account نیازمند ورود، به‌جز Login و AccessDenied
    options.Conventions.AuthorizeFolder("/Account");
    options.Conventions.AllowAnonymousToPage("/Account/Login");
    options.Conventions.AllowAnonymousToPage("/Account/AccessDenied");
});
```
و برای نقش خاص (مثلاً حذف تیکت فقط مدیر) از Attribute استفاده می‌کنیم که در جلسه ۱۰ می‌بینیم: `[Authorize(Roles = "Admin")]`.

## 🧪 سناریوهای قابل تست
| درخواست | نتیجه |
|---|---|
| مهمان → `/Tickets` | 302 → `/Account/Login?ReturnUrl=%2FTickets` |
| ورود با رمز اشتباه | نمایش فرم با پیام «نام کاربری یا رمز عبور اشتباه است.» |
| ورود `user` / `User@123` | ورود موفق + هدایت به داشبورد |
| خروج (POST) | کوکی پاک می‌شود و به داشبورد برمی‌گردیم |
| `user` → `/Tickets/Delete/1` | هدایت به `/Account/AccessDenied` با کد 403 |

## 📂 فایل‌های این جلسه
- [Services/DemoUserStore.cs](../../src/Chapter02.TicketingSystem/Services/DemoUserStore.cs)
- [InputModels/LoginInputModel.cs](../../src/Chapter02.TicketingSystem/InputModels/LoginInputModel.cs)
- [Pages/Account/Login.cshtml](../../src/Chapter02.TicketingSystem/Pages/Account/Login.cshtml)
- [Pages/Account/Login.cshtml.cs](../../src/Chapter02.TicketingSystem/Pages/Account/Login.cshtml.cs)
- [Pages/Account/Logout.cshtml.cs](../../src/Chapter02.TicketingSystem/Pages/Account/Logout.cshtml.cs)
- [Program.cs](../../src/Chapter02.TicketingSystem/Program.cs)

## ✅ خلاصه
- با Cookie Authentication و Claimها (Name، NameIdentifier، Role) کاربر را می‌شناسیم.
- `AuthorizeFolder` و `AllowAnonymousToPage` دسترسی‌ها را متمرکز مدیریت می‌کنند.
- خروج و همه عملیات تغییردهنده باید POST باشند و از `ReturnUrl` فقط اگر محلی بود استفاده شود.
