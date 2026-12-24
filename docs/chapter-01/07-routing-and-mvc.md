# جلسه ۷: مسیریابی در Razor Pages و استفاده همزمان با MVC

## 🎯 هدف این جلسه
- فهمیدن اینکه آدرس صفحات چطور ساخته می‌شود
- اجرای همزمان Razor Pages و Controllerهای MVC در یک پروژه

## 📚 مسیریابی پیش‌فرض در Razor Pages

در Razor Pages، آدرس هر صفحه از **مسیر فایل** آن نسبت به پوشه `Pages` ساخته می‌شود:

| فایل | آدرس |
|---|---|
| `Pages/Index.cshtml` | `/` و `/Index` |
| `Pages/About.cshtml` | `/About` |
| `Pages/Products/Index.cshtml` | `/Products` و `/Products/Index` |
| `Pages/Products/Details.cshtml` | `/Products/Details` |
| `Pages/Help/Index.cshtml` | `/Help` و `/Help/Index` |

## 💻 استفاده از Controllerهای MVC در کنار Razor Pages

در `Program.cs` پروژه دمو، علاوه بر `MapRazorPages()` یک مسیر MVC هم ثبت شده است:

```csharp
builder.Services.AddRazorPages();
builder.Services.AddControllersWithViews();

// ...

app.MapControllerRoute(
    name: "mvc",
    pattern: "mvc/{controller=Status}/{action=Index}/{id?}");

app.MapRazorPages();
```

Controller نمونه در `Controllers/StatusController.cs`:

```csharp
public class StatusController : Controller
{
    public IActionResult Index() => Content("پاسخ از Controller نمونه MVC");

    public IActionResult Details(int id) =>
        Content($"جزئیات شماره {id} از Controller نمونه MVC");
}
```

- آدرس `/mvc/status` → `StatusController.Index`
- آدرس `/mvc/status/details/5` → `StatusController.Details(5)`

## 🔗 لینک‌دهی بین صفحات
```cshtml
<a asp-page="/Products/Index">فهرست محصولات</a>
<a asp-page="/Products/Details" asp-route-id="@product.Id">جزئیات</a>
```
Tag Helperهای `asp-page` و `asp-route-*` آدرس را بر اساس Routing می‌سازند؛ پس اگر مسیر صفحه تغییر کند، لینک‌ها هم خودکار درست می‌مانند.

## 📂 فایل‌های این جلسه
- [Program.cs](../../src/Chapter01.RazorPagesDemo/Program.cs)
- [Controllers/StatusController.cs](../../src/Chapter01.RazorPagesDemo/Controllers/StatusController.cs)
- [Pages/Products/Details.cshtml](../../src/Chapter01.RazorPagesDemo/Pages/Products/Details.cshtml)
- [Pages/Help/Index.cshtml](../../src/Chapter01.RazorPagesDemo/Pages/Help/Index.cshtml)

## ✅ خلاصه
- آدرس صفحه از محل فایل `.cshtml` در پوشه `Pages` گرفته می‌شود.
- با `AddControllersWithViews` و `MapControllerRoute` می‌توان MVC و Razor Pages را با هم داشت.
- از Tag Helperها برای ساخت لینک استفاده کنید تا وابستگی به مسیرها کم شود.
