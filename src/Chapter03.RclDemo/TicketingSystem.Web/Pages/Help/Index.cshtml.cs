using Microsoft.AspNetCore.Mvc.RazorPages;
using TicketingSystem.Rcl;

namespace TicketingSystem.Pages.Help;

// ============================================================================
// جلسه ۶ فصل سوم: بازنویسی (Override) صفحه کتابخانه در پروژه میزبان
//   - در کتابخانه RCL صفحه‌ای با همان مسیر /Help/Index وجود دارد.
//   - چون پروژه میزبان هم فایل Pages/Help/Index.cshtml را دارد، نسخه میزبان
//     در زمان اجرا جایگزین نسخه کتابخانه می‌شود؛ بدون نیاز به تغییر کد RCL!
//   - برای Override کافی است فقط فایل .cshtml را در پوشه هم‌نام بسازیم
//     (PageModel هم می‌تواند مخصوص خود پروژه میزبان باشد).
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
