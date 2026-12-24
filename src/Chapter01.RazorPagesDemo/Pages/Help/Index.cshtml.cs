using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RazorPagesDemo.Pages.Help;

// ============================================================================
// جلسه ۱۴: ساختار پوشه‌ها و مسیریابی صفحات
// این فایل در مسیر Pages/Help/Index.cshtml قرار دارد؛ بنابراین آدرس آن:
//   /Help        (چون نام فایل Index است، در آدرس حذف می‌شود)
//   /Help/Index  (این آدرس هم کار می‌کند)
// ============================================================================
public class IndexModel : PageModel
{
    public void OnGet()
    {
    }
}
