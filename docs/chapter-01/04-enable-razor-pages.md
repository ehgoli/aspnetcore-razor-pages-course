# جلسه ۴: فعال‌سازی Razor Pages در پروژه

## 🎯 هدف این جلسه
- فعال‌کردن Razor Pages در یک پروژه ASP.NET Core (حتی پروژه‌ای که از قالب MVC یا خالی ساخته شده)

## 📚 دو خط کد اصلی

برای فعال‌سازی Razor Pages فقط دو کار لازم است:

۱) **ثبت سرویس‌ها** در `Program.cs`:
```csharp
builder.Services.AddRazorPages();
```

۲) **فعال‌کردن مسیرها (Endpoints)** بعد از ساخت برنامه:
```csharp
app.MapRazorPages();
```

## 🔍 پروژه دمو چه چیزهایی اضافه دارد؟

در پروژه دمو، `AddRazorPages` را با تنظیمات Convention (قراردادهای سراسری) صدا می‌زنیم:

```csharp
builder.Services
    .AddRazorPages(options =>
    {
        options.Conventions.AddPageRoute("/About", "about-us");
        options.Conventions.AuthorizeFolder("/Account");
        // ...
    })
    .AddMvcOptions(options =>
    {
        options.Filters.Add<GlobalHeaderFilter>();
    });
```

و در انتهای Pipeline:
```csharp
app.UseStaticFiles();   // فایل‌های wwwroot
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(   // برای Controller نمونه MVC (جلسه ۷)
    name: "mvc",
    pattern: "mvc/{controller=Status}/{action=Index}/{id?}");

app.MapRazorPages();    // فعال‌سازی Razor Pages
```

## ⚠️ نکات مهم
- ترتیب middleware مهم است: `UseRouting` قبل از `UseAuthorization` و `UseAuthentication` قبل از `UseAuthorization`.
- اگر `MapRazorPages()` را فراموش کنید، آدرس‌ها خطای ۴۰۴ می‌دهند.
- پروژه‌ای که با `dotnet new webapp` ساخته می‌شود این تنظیمات را به‌صورت پیش‌فرض دارد.

## 📂 فایل‌های این جلسه
- [Program.cs](../../src/Chapter01.RazorPagesDemo/Program.cs)
- [RazorPagesDemo.csproj](../../src/Chapter01.RazorPagesDemo/RazorPagesDemo.csproj)
- [appsettings.json](../../src/Chapter01.RazorPagesDemo/appsettings.json)

## ✅ خلاصه
- `AddRazorPages()` سرویس‌ها را ثبت می‌کند و `MapRazorPages()` مسیرهای صفحات را فعال می‌کند.
- تنظیمات Convention و Filterها را می‌توان در همین دو نقطه انجام داد.
- ترتیب Middlewareها را رعایت کنید.
