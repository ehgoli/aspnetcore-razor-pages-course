using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.DependencyInjection;

namespace TicketingSystem.Rcl;

// ============================================================================
// جلسه ۲ و ۷ فصل سوم: نقطه ورود کتابخانه (RCL) به برنامه میزبان
// برنامه میزبان فقط کافی است این Extension Method را صدا بزند:
//     builder.Services.AddTicketingSharedUi();
// و از این پس صفحات، Layout، Partialها و فایل‌های Static کتابخانه در دسترس‌اند.
// ============================================================================
public static class TicketingSystemRclExtensions
{
    // آدرس پایه فایل‌های Static کتابخانه (در مرورگر)
    public const string StaticFilesBasePath = "/_content/TicketingSystem.Rcl";

    public static IServiceCollection AddTicketingSharedUi(this IServiceCollection services)
    {
        // یک سرویس نمونه که اطلاعات کتابخانه را در اختیار صفحات RCL قرار می‌دهد.
        services.AddSingleton(new LibraryInfo(
            Name: "TicketingSystem.Rcl",
            Version: "1.0.0",
            Description: "کتابخانه رابط کاربری مشترک دوره Razor Pages (Layout، Partialها، صفحات راهنما و فایل‌های Static)"));

        // جلسه ۴: افزودن یک مسیر سفارشی برای صفحه پرسش‌های متداول کتابخانه
        // این صفحه هم از مسیر پیش‌فرض /Help/Faq و هم از مسیر کوتاه /faq در دسترس است.
        // نکته: مسیرها به بزرگی و کوچکی حروف حساس نیستند؛ پس نباید مسیر «help/faq» را
        // ثبت کرد چون با مسیر پیش‌فرض /Help/Faq یکسان است و خطای AmbiguousMatch می‌دهد.
        services.Configure<RazorPagesOptions>(options =>
        {
            options.Conventions.AddPageRoute("/Help/Faq", "faq");
        });

        return services;
    }
}

// اطلاعات کتابخانه که از طریق تزریق وابستگی (DI) در صفحات RCL استفاده می‌شود.
public record LibraryInfo(string Name, string Version, string Description);
