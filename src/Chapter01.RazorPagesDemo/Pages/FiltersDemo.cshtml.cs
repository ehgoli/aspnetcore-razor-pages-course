using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorPagesDemo.Filters;

namespace RazorPagesDemo.Pages;

// ============================================================================
// جلسات ۲۷ تا ۲۹: صفحه نمایش Page Filterها
//   - [PageLifecycleFilter] یک فیلتر همزمان (Sync) است که مستقیماً روی PageModel
//     اعمال شده و مراحل چرخه حیات را در هدر X-Filter-Lifecycle می‌نویسد.
//   - [ServiceFilter(typeof(PageAuditFilter))] فیلتر Async ثبت‌شده در DI را اجرا می‌کند.
//   - GlobalHeaderFilter از طریق Program.cs روی همه صفحات اجرا می‌شود.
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
