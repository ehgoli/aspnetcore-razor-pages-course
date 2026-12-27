using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace TicketingSystem.Pages.Errors;

// ============================================================================
// Session 11: Unified HTTP error page (404, 403, 400, 405, etc.)
// Registered in Program.cs with UseStatusCodePagesWithReExecute; any request that
// returns an empty-body response with an error code is routed to this page with the code parameter.
// Note: The middleware preserves the original request method (e.g. POST), so we have
// both GET and POST handlers and ignore the Anti-forgery token.
// ============================================================================
[IgnoreAntiforgeryToken]
public class StatusCodeModel : PageModel
{
    public int Code { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Message { get; private set; } = string.Empty;

    public void OnGet(int? code) => Load(code);

    public void OnPost(int? code) => Load(code);

    private void Load(int? code)
    {
        Code = code ?? 404;

        (Title, Message) = Code switch
        {
            400 => ("درخواست نامعتبر (400)", "اطلاعات ارسال‌شده معتبر نیست یا درخواست ناقص است."),
            401 => ("ورود لازم است (401)", "برای مشاهده این بخش ابتدا باید وارد شوید."),
            403 => ("دسترسی غیرمجاز (403)", "شما اجازه مشاهده این صفحه یا انجام این عملیات را ندارید."),
            404 => ("صفحه پیدا نشد (404)", "صفحه یا تیکتی که به دنبال آن هستید وجود ندارد یا حذف شده است."),
            405 => ("روش غیرمجاز (405)", "این آدرس با روش ارسال درخواست فعلی پشتیبانی نمی‌کند."),
            _ => ($"خطای {Code}", "مشکلی در پردازش درخواست شما پیش آمد.")
        };
    }
}
