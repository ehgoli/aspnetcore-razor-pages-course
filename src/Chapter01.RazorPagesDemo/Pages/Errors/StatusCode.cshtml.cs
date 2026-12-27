using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RazorPagesDemo.Pages.Errors;

// ============================================================================
// Session 32: Unified page for displaying HTTP errors (404, 403, 400, etc.)
// Configured in Program.cs with UseStatusCodePagesWithReExecute.
//
// Important note: The status code middleware re-executes the request with the same original HTTP method (e.g., POST)
// so the error page must have both OnGet and OnPost.
// Also, because the original request may not have an anti-forgery token,
// we have added the IgnoreAntiforgeryToken attribute.
// ============================================================================
[IgnoreAntiforgeryToken]
public class StatusCodeModel : PageModel
{
    public int Code { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Message { get; private set; } = string.Empty;

    public void OnGet(int? code)
    {
        Load(code);
    }

    public void OnPost(int? code)
    {
        Load(code);
    }

    private void Load(int? code)
    {
        Code = code ?? 404;

        (Title, Message) = Code switch
        {
            400 => ("درخواست نامعتبر (400)", "اطلاعات ارسال‌شده معتبر نیست یا درخواست ناقص است."),
            403 => ("دسترسی غیرمجاز (403)", "شما اجازه مشاهده این صفحه یا انجام این عملیات را ندارید."),
            404 => ("صفحه پیدا نشد (404)", "صفحه‌ای که به دنبال آن هستید وجود ندارد یا حذف شده است."),
            405 => ("روش غیرمجاز (405)", "این آدرس با روش ارسال درخواست فعلی پشتیبانی نمی‌کند."),
            _ => ($"خطای {Code}", "مشکلی در پردازش درخواست شما پیش آمد.")
        };
    }
}
