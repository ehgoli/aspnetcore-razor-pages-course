using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RazorPagesDemo.Pages.Errors;

// ============================================================================
// جلسه ۳۲: صفحه یکپارچه برای نمایش خطاهای HTTP (۴۰۴، ۴۰۳، ۴۰۰ و ...)
// در Program.cs با UseStatusCodePagesWithReExecute تنظیم شده است.
//
// نکته مهم: Middleware وضعیت، درخواست را با همان HTTP Method اصلی (مثلاً POST)
// دوباره اجرا می‌کند؛ بنابراین صفحه خطا باید هم OnGet و هم OnPost داشته باشد.
// همچنین چون ممکن است درخواست اصلی توکن Anti-forgery نداشته باشد،
// ویژگی IgnoreAntiforgeryToken را قرار داده‌ایم.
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
