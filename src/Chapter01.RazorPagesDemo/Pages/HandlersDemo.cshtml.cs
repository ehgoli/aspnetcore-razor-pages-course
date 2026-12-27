using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RazorPagesDemo.Pages;

// ============================================================================
// Session 9: Introduction to Page Handlers
// In Razor Pages, instead of naming handlers by HTTP method (as in MVC),
// we can have multiple handlers with different names: OnPostApprove, OnPostReject, etc.
// In HTML, we specify which handler runs with asp-page-handler="Approve".
// ============================================================================
public class HandlersDemoModel : PageModel
{
    // Session 12: TempData for keeping a message after a Redirect (PRG pattern)
    [TempData]
    public string? Message { get; set; }

    // To show which handler ran in the current request
    public string CurrentHandler { get; private set; } = "OnGet";

    public void OnGet()
    {
    }

    // The handler name is generated in the URL as ?handler=Approve.
    // Instead of redirecting, this handler returns the page directly (PageResult).
    public IActionResult OnPostApprove()
    {
        CurrentHandler = nameof(OnPostApprove);
        return Page();
    }

    // This handler uses the Post/Redirect/Get pattern.
    public IActionResult OnPostReject()
    {
        Message = "Handler «رد» (OnPostReject) اجرا شد و با الگوی PRG به همین صفحه برگشتیم.";
        return RedirectToPage();
    }

    // The handler name can also be part of the destination page's URL.
    public IActionResult OnPostDelete()
    {
        Message = "Handler «حذف» (OnPostDelete) اجرا شد. در پروژه واقعی اینجا رکورد حذف می‌شود.";
        return RedirectToPage("/HandlersDemo");
    }
}
