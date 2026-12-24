using Microsoft.AspNetCore.Mvc;

namespace RazorPagesDemo.Controllers;

// ============================================================================
// جلسه ۷: یک Controller ساده MVC در کنار Razor Pages
// مسیر این Controller در Program.cs با MapControllerRoute تعریف شده است:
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
