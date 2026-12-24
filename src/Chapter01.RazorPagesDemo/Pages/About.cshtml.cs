using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RazorPagesDemo.Pages;

// ============================================================================
// جلسه ۳۰: این صفحه از طریق Convention در Program.cs مسیر اضافه /about-us
// را هم گرفته است: options.Conventions.AddPageRoute("/About", "about-us");
// ============================================================================
public class AboutModel : PageModel
{
    public void OnGet()
    {
    }
}
