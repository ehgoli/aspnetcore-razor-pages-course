using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorPagesDemo.Data;
using RazorPagesDemo.Models;

namespace RazorPagesDemo.Pages.Requests;

// ============================================================================
// جلسه ۲۶: مدیریت درخواست‌های چندمرحله‌ای و سناریوهای دارای چند Handler
// این صفحه یک فرم ۳ مرحله‌ای است:
//   مرحله ۱: عنوان، دسته‌بندی و اولویت
//   مرحله ۲: شرح درخواست
//   مرحله ۳: بازبینی و ثبت نهایی
// هر مرحله Handler مخصوص خود را دارد:
//   OnPostNext   → رفتن به مرحله بعد
//   OnPostBack   → برگشت به مرحله قبل
//   OnPostSubmit → ذخیره نهایی در دیتابیس
// نکته: صفحه Requests/New از طریق Convention در Program.cs به PageAuditFilter
// و AuthorizeFilter مجهز شده است.
// ============================================================================
public class NewModel : PageModel
{
    private readonly AppDbContext _db;

    public NewModel(AppDbContext db)
    {
        _db = db;
    }

    [BindProperty]
    public SupportRequest Input { get; set; } = new();

    // شماره مرحله فعلی (۱ تا ۳)؛ از طریق فیلد مخفی فرم بین مراحل رد و بدل می‌شود.
    [BindProperty(SupportsGet = true)]
    public int Step { get; set; } = 1;

    public IActionResult OnGet()
    {
        if (Step is < 1 or > 3)
        {
            Step = 1;
        }

        return Page();
    }

    // دکمه «مرحله بعد»
    public IActionResult OnPostNext()
    {
        // فقط فیلدهای مرحله جاری را اعتبارسنجی می‌کنیم؛ برای همین خطاهای قبلی ModelState را پاک می‌کنیم.
        ModelState.Clear();

        if (Step == 1)
        {
            if (!ValidateProperties(nameof(Input.Title), nameof(Input.Category)))
            {
                return Page();
            }

            Step = 2;
        }
        else if (Step == 2)
        {
            if (!ValidateProperties(nameof(Input.Description)))
            {
                return Page();
            }

            Step = 3;
        }

        return Page();
    }

    // دکمه «مرحله قبل» — داده‌های واردشده در فیلدهای مخفی فرم حفظ می‌شوند.
    public IActionResult OnPostBack()
    {
        ModelState.Clear();
        if (Step > 1)
        {
            Step--;
        }

        return Page();
    }

    // دکمه «ثبت نهایی»
    public async Task<IActionResult> OnPostSubmitAsync()
    {
        ModelState.Clear();

        var step1Valid = ValidateProperties(nameof(Input.Title), nameof(Input.Category));
        var step2Valid = ValidateProperties(nameof(Input.Description));

        if (!step1Valid || !step2Valid)
        {
            // کاربر را به اولین مرحله‌ای که خطا دارد برمی‌گردانیم.
            Step = !step1Valid ? 1 : 2;
            return Page();
        }

        Input.Status = RequestStatus.Pending;
        Input.CreatedAt = DateTime.Now;
        Input.CreatedBy = User.Identity?.Name ?? "نامشخص";

        _db.SupportRequests.Add(Input);
        await _db.SaveChangesAsync();

        TempData["Toast"] = $"درخواست «{Input.Title}» با موفقیت ثبت شد.";
        return RedirectToPage("Index");
    }

    // اعتبارسنجی دستی فقط برای فیلدهای مشخص‌شده (بر اساس DataAnnotations)
    // چون در فرم چندمرحله‌ای، فیلدهای مراحل بعد هنوز پر نشده‌اند.
    private bool ValidateProperties(params string[] propertyNames)
    {
        var isValid = true;

        foreach (var propertyName in propertyNames)
        {
            var property = typeof(SupportRequest).GetProperty(propertyName)!;
            var value = property.GetValue(Input);
            var results = new List<ValidationResult>();

            var propertyIsValid = Validator.TryValidateProperty(
                value,
                new ValidationContext(Input) { MemberName = propertyName },
                results);

            if (!propertyIsValid)
            {
                isValid = false;
                foreach (var result in results)
                {
                    ModelState.AddModelError(
                        $"Input.{propertyName}",
                        result.ErrorMessage ?? "مقدار واردشده معتبر نیست.");
                }
            }
        }

        return isValid;
    }
}
