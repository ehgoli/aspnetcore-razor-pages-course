using Microsoft.AspNetCore.Mvc.RazorPages;

namespace TicketingSystem.Pages.Account;

// ============================================================================
// Session 11: Access denied page (403)
// When a signed-in user lacks the required role (e.g., Admin),
// Cookie Authentication redirects them to this page (AccessDeniedPath).
// ============================================================================
public class AccessDeniedModel : PageModel
{
    public void OnGet()
    {
        // Preserve the actual 403 status code so the browser and tools see an access error.
        Response.StatusCode = StatusCodes.Status403Forbidden;
    }
}
