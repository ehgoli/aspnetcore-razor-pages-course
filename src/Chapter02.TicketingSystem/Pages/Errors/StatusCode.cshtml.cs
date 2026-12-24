using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace TicketingSystem.Pages.Errors;

// ============================================================================
// جلسه ۱۱: صفحه یکپارچه خطاهای HTTP (۴۰۴، ۴۰۳، ۴۰۰، ۴۰۵ و ...)
// در Program.cs با UseStatusCodePagesWithReExecute ثبت شده است؛ هر درخواستی که
// پاسخ بدون بدنه با کد خطا برگرداند، به این صفحه با پارامتر code هدایت می‌شود.
// نکته: Middleware روش درخواست اصلی (مثلاً POST) را حفظ می‌کند؛ پس هر دو
// Handler مربوط به GET و POST را داریم و توکن Anti-forgery را نادیده می‌گیریم.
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
