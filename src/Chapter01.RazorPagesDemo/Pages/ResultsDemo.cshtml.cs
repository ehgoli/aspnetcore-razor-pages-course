using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RazorPagesDemo.Pages;

// ============================================================================
// Session 10: Types of results in ASP.NET Core
// Each handler in a PageModel can return an IActionResult; from Page()
// and RedirectToPage() to NotFound(), BadRequest(), Json(), etc.
// ============================================================================
public class ResultsDemoModel : PageModel
{
    // Demo message shown when the same page is rendered again without a Redirect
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

    // NotFoundResult → status code 404; with UseStatusCodePagesWithReExecute, the custom 404 page is displayed.
    public IActionResult OnPostNotFound() => NotFound();

    // BadRequestResult → status code 400
    public IActionResult OnPostBadRequest() => BadRequest();

    // JsonResult → return JSON (e.g., for AJAX calls)
    public IActionResult OnPostJson() => new JsonResult(new
    {
        message = "سلام از JsonResult!",
        handler = nameof(OnPostJson),
        time = DateTime.Now.ToString("HH:mm:ss")
    });

    // ContentResult → return plain text
    public IActionResult OnPostContent() => Content("این متن با ContentResult برگردانده شد.");

    // StatusCodeResult → any custom status code (here 418 as an example)
    public IActionResult OnPostTeapot() => StatusCode(StatusCodes.Status418ImATeapot);
}
