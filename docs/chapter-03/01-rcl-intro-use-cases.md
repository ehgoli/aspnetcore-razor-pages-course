# جلسه ۱: معرفی Razor Class Library و کاربردهای آن

## 🎯 هدف این جلسه
- آشنایی با مفهوم **Razor Class Library** (به‌اختصار RCL)
- فهمیدن اینکه چه زمانی و چرا از RCL استفاده می‌کنیم

## 📚 Razor Class Library چیست؟
Razor Class Library یک پروژه کتابخانه‌ای در ASP.NET Core است که برخلاف کتابخانه‌های معمولی، می‌تواند شامل **فایل‌های Razor** هم باشد:
- صفحات کامل Razor Pages (فایل `.cshtml` + `.cshtml.cs`)
- Viewها و Partial Viewها
- Layoutها
- View Componentها و Tag Helperها
- فایل‌های استاتیک مثل CSS، JavaScript و تصاویر

کتابخانه را یک بار می‌سازید، به‌صورت بسته NuGet یا `ProjectReference` در پروژه‌های دیگر استفاده می‌کنید و همه آن صفحات و فایل‌ها در پروژه میزبان در دسترس قرار می‌گیرند.

## 📚 تفاوت RCL با Class Library معمولی
| ویژگی | Class Library معمولی | Razor Class Library |
|---|---|---|
| کد C# | ✅ | ✅ |
| فایل‌های `.cshtml` (صفحات/Partial/Layout) | ❌ | ✅ |
| فایل‌های استاتیک (`wwwroot`) | ❌ | ✅ |
| SDK پروژه | `Microsoft.NET.Sdk` | `Microsoft.NET.Sdk.Razor` |
| تنظیم `AddRazorSupportForMvc` | لازم نیست | لازم است |

## 🎯 کاربردهای RCL
1. **اشتراک‌گذاری UI بین چند پروژه:** مثلاً یک نوار بالا، فوتر، Layout و صفحات راهنما/پرسش‌های متداول که در چند سامانه یکسان هستند.
2. **کتابخانه‌های آماده:** کتابخانه‌هایی مثل **Microsoft.AspNetCore.Identity.UI** (صفحات ورود/ثبت‌نام Identity) خودشان RCL هستند؛ یعنی صفحات Login و Register از داخل یک RCL می‌آیند و شما می‌توانید آن‌ها را بازنویسی (Override) کنید.
3. **طراحی سیستم (Design System):** اجزای رابط کاربری مشترک یک سازمان به‌صورت کتابخانه.
4. **تبدیل بخش‌های قابل‌استفاده‌مجدد یک پروژه به کتابخانه:** همان کاری که در این فصل با بخشی از پروژه فصل دوم انجام می‌دهیم.

## 🗂️ ساختار این فصل
در این فصل دو پروژه داریم:
```
Chapter03.RclDemo/
├── TicketingSystem.Rcl/     ← کتابخانه RCL (Layout، Partialها، صفحات راهنما، فایل‌های Static)
└── TicketingSystem.Web/     ← پروژه میزبان (نسخه کامل پروژه فصل دوم + ارجاع به RCL)
```
- پروژه **میزبان** همان سیستم تیکت فصل دوم است که به کتابخانه ارجاع می‌دهد.
- کتابخانه `TicketingSystem.Rcl` شامل Layout مشترک، Partialهای `_Toast` و `_ValidationScriptsPartial`، صفحات `Help/Index` و `Help/Faq` و فایل‌های `library.css` و `library.js` است.

## 📂 فایل‌های این جلسه
- [TicketingSystem.Rcl.csproj](../../src/Chapter03.RclDemo/TicketingSystem.Rcl/TicketingSystem.Rcl.csproj)
- [TicketingSystem.Web.csproj](../../src/Chapter03.RclDemo/TicketingSystem.Web/TicketingSystem.Web.csproj)
- [TicketingSystemRclExtensions.cs](../../src/Chapter03.RclDemo/TicketingSystem.Rcl/TicketingSystemRclExtensions.cs)

## ✅ خلاصه
- RCL کتابخانه‌ای است که صفحات Razor، Layout، Partial و فایل‌های استاتیک را بین پروژه‌ها به اشتراک می‌گذارد.
- صفحات Identity UI خود ASP.NET Core نمونه‌ای معروف از RCL هستند.
- در این فصل بخش‌های مشترک پروژه تیکت را به یک RCL منتقل می‌کنیم.
