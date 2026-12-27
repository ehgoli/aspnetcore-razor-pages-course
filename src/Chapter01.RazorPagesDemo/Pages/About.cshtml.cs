using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RazorPagesDemo.Pages;

// ============================================================================
// Session 30: This page also gets the extra route /about-us through a convention
// in Program.cs: options.Conventions.AddPageRoute("/About", "about-us");
// ============================================================================
public class AboutModel : PageModel
{
    public void OnGet()
    {
    }
}
