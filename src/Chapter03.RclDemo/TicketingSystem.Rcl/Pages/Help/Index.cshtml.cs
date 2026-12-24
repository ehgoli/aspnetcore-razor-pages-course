using Microsoft.AspNetCore.Mvc.RazorPages;

namespace TicketingSystem.Rcl.Pages.Help;

// ============================================================================
// جلسه ۴ فصل سوم: یک صفحه کامل Razor Page داخل کتابخانه RCL
//   - این صفحه از طریق DI به سرویس LibraryInfo (ثبت‌شده در AddTicketingSharedUi) دسترسی دارد.
//   - پروژه میزبان می‌تواند همین مسیر (/Help/Index) را با یک صفحه هم‌نام در پوشه Pages خودش
//     بازنویسی (Override) کند؛ در آن صورت نسخه پروژه میزبان نمایش داده می‌شود (جلسه ۶).
// ============================================================================
public class IndexModel : PageModel
{
    private readonly LibraryInfo _library;

    public IndexModel(LibraryInfo library)
    {
        _library = library;
    }

    public LibraryInfo Library => _library;

    public void OnGet()
    {
    }
}
