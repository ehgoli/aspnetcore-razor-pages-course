using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RazorPagesDemo.Pages.Account;

// ============================================================================
// Sessions 31 and 32: "Access Denied" page
// This page is specified as AccessDeniedPath in the cookie settings.
// We explicitly set the response status code to 403 so the page actually returns 403.
// ============================================================================
public class AccessDeniedModel : PageModel
{
    public void OnGet()
    {
        Response.StatusCode = StatusCodes.Status403Forbidden;
    }
}
