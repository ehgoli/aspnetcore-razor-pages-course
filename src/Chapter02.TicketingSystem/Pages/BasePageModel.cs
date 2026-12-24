using System.Security.Claims;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace TicketingSystem.Pages;

// ============================================================================
// کلاس پایه برای PageModelها: دسترسی راحت‌تر به اطلاعات کاربر جاری
// (در جلسه ۴ فصل دوم توضیح داده شده است)
// ============================================================================
public abstract class BasePageModel : PageModel
{
    // نام کاربری (ClaimTypes.NameIdentifier) — برای بررسی مالکیت تیکت‌ها
    protected string UserName => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

    // نام نمایشی کاربر (ClaimTypes.Name) — برای نمایش در رابط کاربری
    protected string DisplayName => User.Identity?.Name ?? string.Empty;

    protected bool IsAuthenticated => User.Identity?.IsAuthenticated == true;
    protected bool IsAdmin => User.IsInRole("Admin");
    protected bool IsAgent => User.IsInRole("Agent");

    // کارشناس یا مدیر: دسترسی کامل به همه تیکت‌ها
    protected bool IsStaff => IsAdmin || IsAgent;

    // نسخه عمومی برای استفاده در Viewها (مثلاً Pages/Index.cshtml)
    public bool IsStaffMember => IsStaff;
}
