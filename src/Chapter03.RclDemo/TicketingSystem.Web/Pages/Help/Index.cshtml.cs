using Microsoft.AspNetCore.Mvc.RazorPages;
using TicketingSystem.Rcl;

namespace TicketingSystem.Pages.Help;

// ============================================================================
// Session 6 of Chapter 3: Overriding the library page in the host project
//   - The RCL library has a page at the same path, /Help/Index.
//   - Because the host project also has a Pages/Help/Index.cshtml file, the host version
//     replaces the library version at runtime; without changing any RCL code!
//   - To override, you only need to create a .cshtml file in a folder with the same name
//     (the PageModel can also be specific to the host project).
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
