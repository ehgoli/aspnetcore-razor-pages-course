using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TicketingSystem.Data;
using TicketingSystem.Models;

namespace TicketingSystem.Pages.Tickets;

// ============================================================================
// جلسه ۱۰: حذف تیکت (فقط مدیر سیستم)
//   - صفحه حذف الگوی دو مرحله‌ای دارد: GET برای نمایش تأییدیه، POST برای حذف واقعی.
//   - Authorize(Roles = "Admin") باعث می‌شود کاربر عادی/کارشناس به AccessDenied (۴۰۳) برود.
//   - پاسخ‌های تیکت به‌خاطر Cascade Delete در DbContext همراه تیکت حذف می‌شوند.
// ============================================================================
[Authorize(Roles = "Admin")]
public class DeleteModel : BasePageModel
{
    private readonly AppDbContext _db;

    public DeleteModel(AppDbContext db)
    {
        _db = db;
    }

    public Ticket Ticket { get; private set; } = default!;
    public int ReplyCount { get; private set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var ticket = await _db.Tickets
            .Include(t => t.Replies)
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id);

        if (ticket is null)
        {
            return NotFound();
        }

        Ticket = ticket;
        ReplyCount = ticket.Replies.Count;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var ticket = await _db.Tickets.FindAsync(id);
        if (ticket is null)
        {
            return NotFound();
        }

        _db.Tickets.Remove(ticket);
        await _db.SaveChangesAsync();

        TempData["Toast"] = $"تیکت «{ticket.Title}» حذف شد.";
        return RedirectToPage("Index");
    }
}
