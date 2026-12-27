using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorPagesDemo.Filters;

namespace RazorPagesDemo.Pages;

// ============================================================================
// Sessions 27 to 29: Page demonstrating Page Filters
//   - [PageLifecycleFilter] is a synchronous (Sync) filter applied directly to the
//     PageModel and writes the lifecycle stages to the X-Filter-Lifecycle header.
//   - [ServiceFilter(typeof(PageAuditFilter))] runs the Async filter registered in DI.
//   - GlobalHeaderFilter runs on all pages via Program.cs.
// ============================================================================
[PageLifecycleFilter]
[ServiceFilter(typeof(PageAuditFilter))]
public class FiltersDemoModel : PageModel
{
    public void OnGet()
    {
    }

    public IActionResult OnPostPing()
    {
        TempData["Message"] = "Handler «OnPostPing» اجرا شد؛ فیلترها در این درخواست POST هم دوباره اجرا شدند.";
        return RedirectToPage();
    }
}
