using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorPagesDemo.Data;
using RazorPagesDemo.Models;

namespace RazorPagesDemo.Pages.Requests;

// ============================================================================
// Session 26: Handling multi-step requests and scenarios with multiple handlers
// This page is a 3-step form:
//   Step 1: Title, category, and priority
//   Step 2: Request description
//   Step 3: Review and final submission
// Each step has its own handler:
//   OnPostNext   → go to the next step
//   OnPostBack   → go back to the previous step
//   OnPostSubmit → save finally to the database
// Note: The Requests/New page is configured via conventions in Program.cs with PageAuditFilter
// and AuthorizeFilter.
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

    // Current step number (1 to 3); passed between steps through a hidden form field.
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

    // "Next step" button
    public IActionResult OnPostNext()
    {
        // We validate only the current step's fields; therefore we clear previous ModelState errors.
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

    // "Previous step" button — entered data is preserved in the form's hidden fields.
    public IActionResult OnPostBack()
    {
        ModelState.Clear();
        if (Step > 1)
        {
            Step--;
        }

        return Page();
    }

    // "Final submit" button
    public async Task<IActionResult> OnPostSubmitAsync()
    {
        ModelState.Clear();

        var step1Valid = ValidateProperties(nameof(Input.Title), nameof(Input.Category));
        var step2Valid = ValidateProperties(nameof(Input.Description));

        if (!step1Valid || !step2Valid)
        {
            // Return the user to the first step that has an error.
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

    // Manual validation only for the specified fields (based on DataAnnotations)
    // Because in a multi-step form, later steps' fields are not filled yet.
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
