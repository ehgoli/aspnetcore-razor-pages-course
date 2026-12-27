using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RazorPagesDemo.Pages.Account;

// ============================================================================
// Session 31: This page is accessible only to signed-in users because of the
// AuthorizeFolder("/Account") convention.
// ============================================================================
public class ProfileModel : PageModel
{
    public void OnGet()
    {
    }
}
