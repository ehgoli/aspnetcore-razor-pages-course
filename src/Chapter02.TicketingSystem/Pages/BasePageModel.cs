using System.Security.Claims;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace TicketingSystem.Pages;

// ============================================================================
// Base class for PageModels: convenient access to the current user's information
// (explained in Session 4 of Chapter 2)
// ============================================================================
public abstract class BasePageModel : PageModel
{
    // Username (ClaimTypes.NameIdentifier) — used to check ticket ownership
    protected string UserName => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

    // User display name (ClaimTypes.Name) — used for display in the UI
    protected string DisplayName => User.Identity?.Name ?? string.Empty;

    protected bool IsAuthenticated => User.Identity?.IsAuthenticated == true;
    protected bool IsAdmin => User.IsInRole("Admin");
    protected bool IsAgent => User.IsInRole("Agent");

    // Agent or admin: full access to all tickets
    protected bool IsStaff => IsAdmin || IsAgent;

    // Public version for use in Views (e.g., Pages/Index.cshtml)
    public bool IsStaffMember => IsStaff;
}
