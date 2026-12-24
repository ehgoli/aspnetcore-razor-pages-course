# جلسه ۲: مقایسه معماری Razor Pages با MVC؛ مزایا و معایب

## 🎯 هدف این جلسه
- مقایسه ساختار پروژه MVC با Razor Pages
- شناخت مزایا و معایب هر کدام و انتخاب درست

## 📚 مقایسه به زبان ساده

### در MVC
برای صفحه «ورود»، یک Controller داریم با Actionهایی مثل `Login` و یک View جداگانه:

```
Controllers/AccountController.cs      →  منطق (Login GET / Login POST)
Views/Account/Login.cshtml            →  ظاهر صفحه
```

### در Razor Pages
برای صفحه «ورود» یک پوشه/فایل داریم که ظاهر و منطق کنار هم هستند:

```
Pages/Account/Login.cshtml            →  ظاهر صفحه
Pages/Account/Login.cshtml.cs         →  کلاس PageModel (منطق صفحه)
```

هر صفحه یک **PageModel** دارد که از `PageModel` ارث‌بری می‌کند و متدهایی مثل `OnGet` و `OnPost` دارد:

```csharp
public class LoginModel : PageModel
{
    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        // منطق ارسال فرم ورود
    }
}
```

## ⚖️ مزایا و معایب

### مزایای Razor Pages
- **سادگی و خوانایی:** ظاهر و منطق یک صفحه کنار هم هستند؛ پیدا کردن کد هر صفحه راحت است.
- **مناسب فرم‌ها:** برای صفحاتی که فرم دارند (ثبت، ویرایش، حذف و ...) عالی است.
- **کمتر شدن Boilerplate:** نیازی به ساخت Controller و Action جدا برای هر صفحه نیست.
- **همه امکانات MVC:** Routing، Model Binding، Validation، Filterها و DI به همان شکل کار می‌کنند.
- **قابل ترکیب با MVC:** می‌توانید در یک پروژه هم Razor Pages و هم Controller داشته باشید.

### معایب / محدودیت‌ها
- برای **APIهای خالص JSON** یا سناریوهای پیچیده‌ای که یک Action باید چند View مختلف برگرداند، Controllerها طبیعی‌تر هستند.
- اگر تیم عادت شدیدی به ساختار Controller/View دارد، تغییر ذهنیت اولیه کمی زمان می‌برد.
- صفحات بزرگ با Handlerهای زیاد باید خوب سازمان‌دهی شوند (مثلاً استفاده از Partial و ViewComponent).

## 💻 نمونه واقعی در پروژه
در پروژه دمو هر دو مدل را داریم:
- صفحه ورود: `Pages/Account/Login.cshtml` + `Login.cshtml.cs` (Razor Pages)
- یک Controller نمونه: `Controllers/StatusController.cs` (MVC)

## 📂 فایل‌های این جلسه
- [Pages/Account/Login.cshtml](../../src/Chapter01.RazorPagesDemo/Pages/Account/Login.cshtml)
- [Pages/Account/Login.cshtml.cs](../../src/Chapter01.RazorPagesDemo/Pages/Account/Login.cshtml.cs)
- [Controllers/StatusController.cs](../../src/Chapter01.RazorPagesDemo/Controllers/StatusController.cs)

## ✅ خلاصه
- در Razor Pages هر صفحه یک فایل `.cshtml` و یک `PageModel` دارد.
- Razor Pages برای صفحات وب و فرم‌محور ساده‌تر است؛ MVC برای APIها و کنترلرهای عمومی‌تر مناسب‌تر است.
- هر دو می‌توانند در یک پروژه کنار هم باشند.
