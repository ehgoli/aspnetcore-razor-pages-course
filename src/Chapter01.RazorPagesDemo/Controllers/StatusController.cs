using Microsoft.AspNetCore.Mvc;

namespace RazorPagesDemo.Controllers;

// ============================================================================
// Session 7: A simple MVC controller alongside Razor Pages
// This controller's route is defined in Program.cs with MapControllerRoute:
//   /mvc/status             → StatusController.Index
//   /mvc/status/details/5   → StatusController.Details(id = 5)
// ============================================================================
public class StatusController : Controller
{
    public IActionResult Index()
    {
        return Content("✅ Controller سنتی MVC هم در کنار Razor Pages کار می‌کند. مسیر: /mvc/status");
    }

    public IActionResult Details(int id)
    {
        return Content($"پاسخ از MVC Controller — شناسه دریافتی از مسیر: {id}");
    }
}
