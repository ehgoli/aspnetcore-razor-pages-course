using Microsoft.AspNetCore.Mvc.RazorPages;

namespace TicketingSystem.Rcl.Pages.Help;

// ============================================================================
// Session 4 and 6, Chapter 3: Frequently Asked Questions (FAQ) from inside the RCL library
//   - This page is not overridden in the host project, so the RCL version is always displayed.
//   - In addition to the default route /Help/Faq, a custom route
//     named /faq is also registered for it in the library's extension method (AddPageRoute).
// ============================================================================
public class FaqModel : PageModel
{
    public record FaqItem(string Question, string Answer);

    public List<FaqItem> Items { get; } =
    [
        new("چطور یک تیکت جدید ثبت کنم؟",
            "پس از ورود به سامانه، از منوی «ثبت تیکت جدید» استفاده کنید. عنوان، دسته‌بندی، اولویت و شرح مشکل را وارد کنید."),
        new("چرا تیکت‌های دیگران را نمی‌بینم؟",
            "کاربران عادی فقط تیکت‌های خودشان را می‌بینند. کارشناسان (Agent) و مدیران (Admin) به همه تیکت‌ها دسترسی دارند."),
        new("یادداشت داخلی چیست؟",
            "یادداشت داخلی فقط برای کارشناسان و مدیران نمایش داده می‌شود و کاربر عادی آن را نمی‌بیند."),
        new("وضعیت‌های تیکت به چه معناست؟",
            "باز: تیکت جدید و بررسی‌نشده. در حال بررسی: کارشناس در حال پیگیری است. در انتظار پاسخ کاربر: منتظر پاسخ شما هستیم. بسته شده: تیکت پایان یافته است."),
        new("چرا این صفحه از کتابخانه RCL می‌آید؟",
            "صفحات راهنما و پرسش‌های متداول بین چند پروژه مشترک هستند؛ قرار دادن آن‌ها در RCL باعث می‌شود یک بار نوشته شوند و در همه پروژه‌ها استفاده شوند.")
    ];

    public void OnGet()
    {
    }
}
