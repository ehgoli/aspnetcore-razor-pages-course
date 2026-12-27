using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RazorPagesDemo.Pages;

// ============================================================================
// Session 12: Passing data with ViewData and TempData
//   - ViewData: valid only for the current request (like ViewData["Title"]).
//   - TempData: also available in the next request (after a Redirect), then cleared.
// ============================================================================
public class ViewDataDemoModel : PageModel
{
    // TempData can be defined as a property with the [TempData] attribute.
    [TempData]
    public string? FlashMessage { get; set; }

    public void OnGet()
    {
        // ViewData values are only for this request and can also be used in the Layout.
        ViewData["Message"] = "این مقدار با ViewData در همین درخواست ارسال شده و در رندر شدن صفحه دیده می‌شود.";
    }

    public IActionResult OnPost()
    {
        // The TempData value is saved and read in the next request after a Redirect.
        FlashMessage = $"این پیام با TempData ارسال شد و بعد از Redirect نمایش داده می‌شود. زمان: {DateTime.Now:HH:mm:ss}";
        return RedirectToPage();
    }
}
