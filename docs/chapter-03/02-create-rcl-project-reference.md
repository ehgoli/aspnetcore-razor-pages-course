# جلسه ۲: ساخت Razor Class Library و ارجاع آن به پروژه اصلی

## 🎯 هدف این جلسه
- ساخت پروژه RCL با `dotnet new razorclasslib`
- ارجاع پروژه میزبان به کتابخانه با `ProjectReference`
- آشنایی با Extension Method کتابخانه برای ثبت در DI (`AddTicketingSharedUi`)

## 🛠️ ۱) ساخت پروژه کتابخانه
```bash
dotnet new razorclasslib -n TicketingSystem.Rcl
```
فایل پروژه ساخته‌شده (`TicketingSystem.Rcl.csproj`) چنین شکلی دارد:
```xml
<Project Sdk="Microsoft.NET.Sdk.Razor">
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <AddRazorSupportForMvc>true</AddRazorSupportForMvc>
  </PropertyGroup>
  <ItemGroup>
    <FrameworkReference Include="Microsoft.AspNetCore.App" />
  </ItemGroup>
</Project>
```
- **`Sdk="Microsoft.NET.Sdk.Razor"`**: برای کامپایل کردن فایل‌های `.cshtml` و `.razor` در کتابخانه.
- **`AddRazorSupportForMvc=true`**: برای اینکه صفحات Razor Pages و Viewهای MVC داخل کتابخانه کار کنند (نه فقط Blazor).
- **`FrameworkReference Include="Microsoft.AspNetCore.App"`**: دسترسی به APIهای ASP.NET Core بدون نیاز به نصب پکیج‌های جدا (به‌جای `PackageReference`).

## 🛠️ ۲) ارجاع پروژه میزبان به کتابخانه
در فایل `TicketingSystem.Web.csproj`:
```xml
<ItemGroup>
  <ProjectReference Include="..\TicketingSystem.Rcl\TicketingSystem.Rcl.csproj" />
</ItemGroup>
```
یا با CLI:
```bash
cd TicketingSystem.Web
dotnet add reference ../TicketingSystem.Rcl/TicketingSystem.Rcl.csproj
```
نکته: پروژه میزبان یک پروژه Web SDK معمولی (`Microsoft.NET.Sdk.Web`) است و نام اسمبلی آن `TicketingSystem.Web` است. چون `RootNamespace` را `TicketingSystem` گذاشته‌ایم، namespaceهای صفحات فصل دوم (مثل `TicketingSystem.Pages.Tickets`) بدون تغییر کار می‌کنند.

## 🛠️ ۳) Extension Method کتابخانه
کتابخانه یک متد توسعه برای `IServiceCollection` دارد تا پروژه میزبان فقط با یک خط آن را فعال کند. فایل `TicketingSystemRclExtensions.cs`:
```csharp
namespace TicketingSystem.Rcl;

public record LibraryInfo(string Name, string Version, string Description);

public static class TicketingSystemRclExtensions
{
    // آدرس پایه فایل‌های Static کتابخانه در مرورگر
    public const string StaticFilesBasePath = "/_content/TicketingSystem.Rcl";

    public static IServiceCollection AddTicketingSharedUi(this IServiceCollection services)
    {
        // ثبت اطلاعات کتابخانه برای استفاده در صفحات RCL از طریق DI
        services.AddSingleton(new LibraryInfo(
            Name: "TicketingSystem.Rcl",
            Version: "1.0.0",
            Description: "کتابخانه رابط کاربری مشترک دوره Razor Pages (Layout، Partialها، صفحات راهنما و فایل‌های Static)"));

        // جلسه ۴: مسیر سفارشی /faq برای صفحه پرسش‌های متداول کتابخانه
        services.Configure<RazorPagesOptions>(options =>
        {
            options.Conventions.AddPageRoute("/Help/Faq", "faq");
        });

        return services;
    }
}
```
و در `Program.cs` پروژه میزبان:
```csharp
using TicketingSystem.Rcl;
// ...
builder.Services.AddTicketingSharedUi();
```
همین یک خط، سرویس `LibraryInfo` و مسیر سفارشی `/faq` را فعال می‌کند. بقیه چیزها (Layout، Partialها، صفحات و فایل‌های استاتیک) به‌خاطر `ProjectReference` و قرار داشتن در مسیرهای استاندارد، خودکار در دسترس هستند.

## 🔍 نکته: چرا Extension Method؟
اگر پروژه میزبان مجبور باشد چندین سرویس و تنظیمات کتابخانه را تک‌تک ثبت کند، استفاده از کتابخانه سخت می‌شود. Extension Method یک «نقطه ورود واحد» می‌سازد و جزئیات داخلی کتابخانه را پنهان می‌کند. این الگو در خود ASP.NET Core هم رایج است (مثل `AddIdentityUI`، `AddControllersWithViews` و ...).

## 📂 فایل‌های این جلسه
- [TicketingSystem.Rcl.csproj](../../src/Chapter03.RclDemo/TicketingSystem.Rcl/TicketingSystem.Rcl.csproj)
- [TicketingSystemRclExtensions.cs](../../src/Chapter03.RclDemo/TicketingSystem.Rcl/TicketingSystemRclExtensions.cs)
- [TicketingSystem.Web.csproj](../../src/Chapter03.RclDemo/TicketingSystem.Web/TicketingSystem.Web.csproj)
- [Program.cs](../../src/Chapter03.RclDemo/TicketingSystem.Web/Program.cs)

## ✅ خلاصه
- RCL با `Sdk="Microsoft.NET.Sdk.Razor"` و `AddRazorSupportForMvc=true` ساخته می‌شود.
- پروژه میزبان با `ProjectReference` به کتابخانه ارجاع می‌دهد.
- Extension Method مثل `AddTicketingSharedUi()` ثبت سرویس‌ها و تنظیمات کتابخانه را ساده می‌کند.
