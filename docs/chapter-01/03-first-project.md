# جلسه ۳: ایجاد اولین پروژه Razor Pages و بررسی ساختار آن

## 🎯 هدف این جلسه
- ساخت پروژه جدید Razor Pages
- آشنایی با پوشه‌ها و فایل‌های اصلی پروژه

## 🛠️ ساخت پروژه
با دستور زیر یک پروژه Razor Pages می‌سازیم:

```bash
dotnet new webapp -n RazorPagesDemo
cd RazorPagesDemo
dotnet run
```

قالب `webapp` به‌صورت پیش‌فرض یک پروژه Razor Pages است.

## 📁 ساختار پروژه
```
RazorPagesDemo/
├── Pages/                      ← صفحات سایت
│   ├── Shared/
│   │   ├── _Layout.cshtml      ← قالب مشترک همه صفحات
│   │   └── _ValidationScriptsPartial.cshtml
│   ├── _ViewImports.cshtml     ← usingها و Tag Helperهای مشترک
│   ├── _ViewStart.cshtml       ← تعیین Layout پیش‌فرض
│   ├── Index.cshtml            ← صفحه اصلی (آدرس /)
│   └── Index.cshtml.cs         ← PageModel صفحه اصلی
├── wwwroot/                    ← فایل‌های استاتیک (css، js، تصاویر)
│   ├── css/site.css
│   └── lib/                    ← Bootstrap، jQuery و ...
├── appsettings.json            ← تنظیمات برنامه
├── Program.cs                  ← نقطه شروع و پیکربندی
└── RazorPagesDemo.csproj       ← فایل پروژه
```

## 💻 فایل Program.cs اولیه
```csharp
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();
app.MapRazorPages();

app.Run();
```

## 💻 اولین صفحه: Pages/Index.cshtml
```cshtml
@page
@model IndexModel

<h1>سلام دنیا!</h1>
<p>اولین صفحه Razor Pages من</p>
```

نکته مهم: وجود `@page` در ابتدای فایل، این فایل را به یک **Razor Page** تبدیل می‌کند. بدون `@page`، فایل فقط یک View معمولی است.

## 📂 فایل‌های این جلسه
- [RazorPagesDemo.csproj](../../src/Chapter01.RazorPagesDemo/RazorPagesDemo.csproj)
- [Program.cs](../../src/Chapter01.RazorPagesDemo/Program.cs)
- [Pages/Index.cshtml](../../src/Chapter01.RazorPagesDemo/Pages/Index.cshtml)
- [Pages/Index.cshtml.cs](../../src/Chapter01.RazorPagesDemo/Pages/Index.cshtml.cs)
- [Pages/Shared/_Layout.cshtml](../../src/Chapter01.RazorPagesDemo/Pages/Shared/_Layout.cshtml)
- [wwwroot/css/site.css](../../src/Chapter01.RazorPagesDemo/wwwroot/css/site.css)

## ✅ خلاصه
- با `dotnet new webapp` پروژه Razor Pages ساخته می‌شود.
- صفحات در پوشه `Pages` قرار می‌گیرند و فایل‌های استاتیک در `wwwroot`.
- `@page` در ابتدای فایل `.cshtml` آن را تبدیل به Razor Page می‌کند.
