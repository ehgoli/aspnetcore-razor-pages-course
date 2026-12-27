using Microsoft.AspNetCore.Mvc.RazorPages;

namespace TicketingSystem.Rcl.Pages.Help;

// ============================================================================
// Session 4, Chapter 3: A complete Razor Page inside the RCL library
//   - This page accesses the LibraryInfo service (registered in AddTicketingSharedUi) via DI.
//   - The host project can override this same route (/Help/Index) with a same-named page in its own Pages folder;
//     in that case, the host project's version is displayed (Session 6).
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
