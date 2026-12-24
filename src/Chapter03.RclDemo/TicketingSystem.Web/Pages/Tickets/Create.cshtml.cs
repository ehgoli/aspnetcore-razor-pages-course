using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TicketingSystem.Data;
using TicketingSystem.InputModels;
using TicketingSystem.Models;

namespace TicketingSystem.Pages.Tickets;

// ============================================================================
// جلسه ۸: ثبت تیکت جدید
//   - فرم با TicketInputModel کار می‌کند (نه خود موجودیت) تا از Overposting جلوگیری شود.
//   - فیلدهای CreatedBy و Status و تاریخ‌ها در سرور مقداردهی می‌شوند.
//   - این صفحه از طریق Convention پوشه /Tickets فقط برای کاربران واردشده باز است.
// ============================================================================
public class CreateModel : BasePageModel
{
    private readonly AppDbContext _db;

    public CreateModel(AppDbContext db)
    {
        _db = db;
    }

    [BindProperty]
    public TicketInputModel Input { get; set; } = new();

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var ticket = new Ticket
        {
            Title = Input.Title.Trim(),
            Description = Input.Description.Trim(),
            Category = Input.Category,
            Priority = Input.Priority,
            Status = TicketStatus.Open,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now,
            CreatedBy = UserName,
            CreatedByName = DisplayName
        };

        _db.Tickets.Add(ticket);
        await _db.SaveChangesAsync();

        TempData["Toast"] = $"تیکت «{ticket.Title}» با موفقیت ثبت شد. شماره پیگیری: {ticket.Id}";
        return RedirectToPage("Details", new { id = ticket.Id });
    }
}
