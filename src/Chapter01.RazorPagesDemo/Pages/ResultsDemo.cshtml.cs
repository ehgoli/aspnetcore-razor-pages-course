using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RazorPagesDemo.Pages;

// ============================================================================
// جلسه ۱۰: انواع خروجی‌ها (Resultها) در ASP.NET Core
// هر Handler در PageModel می‌تواند یک IActionResult برمی‌گرداند؛ از Page()
// و RedirectToPage() گرفته تا NotFound()، BadRequest()، Json() و ...
// ============================================================================
public class ResultsDemoModel : PageModel
{
    // پیام نمایشی وقتی همان صفحه بدون Redirect دوباره رندر می‌شود
    public string? Info { get; private set; }

    public void OnGet()
    {
    }

    public IActionResult OnPostStayHere()
    {
        Info = "PageResult: همان صفحه دوباره رندر شد (بدون Redirect).";
        return Page();
    }

    public IActionResult OnPostGoToProducts() => RedirectToPage("/Products/Index");

    public IActionResult OnPostGoToProductDetails() =>
        RedirectToPage("/Products/Details", new { id = 1 });

    // NotFoundResult → کد وضعیت 404؛ با UseStatusCodePagesWithReExecute صفحه سفارشی ۴۰۴ نمایش داده می‌شود.
    public IActionResult OnPostNotFound() => NotFound();

    // BadRequestResult → کد وضعیت 400
    public IActionResult OnPostBadRequest() => BadRequest();

    // JsonResult → برگرداندن JSON (مثلاً برای فراخوانی با AJAX)
    public IActionResult OnPostJson() => new JsonResult(new
    {
        message = "سلام از JsonResult!",
        handler = nameof(OnPostJson),
        time = DateTime.Now.ToString("HH:mm:ss")
    });

    // ContentResult → برگرداندن متن ساده
    public IActionResult OnPostContent() => Content("این متن با ContentResult برگردانده شد.");

    // StatusCodeResult → هر کد وضعیت دلخواه (اینجا 418 به‌عنوان نمونه)
    public IActionResult OnPostTeapot() => StatusCode(StatusCodes.Status418ImATeapot);
}
