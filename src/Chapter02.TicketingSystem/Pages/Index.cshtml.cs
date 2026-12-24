using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TicketingSystem.Data;
using TicketingSystem.Models;

namespace TicketingSystem.Pages;

// ============================================================================
// جلسه ۳: داشبورد پروژه
//   - برای مهمان: صفحه معرفی و لینک ورود
//   - برای کاربر عادی: آمار و تیکت‌های خودش
//   - برای کارشناس و مدیر: آمار و تیکت‌های همه کاربران
// ============================================================================
public class IndexModel : BasePageModel
{
    private readonly AppDbContext _db;

    public IndexModel(AppDbContext db)
    {
        _db = db;
    }

    public int TotalCount { get; private set; }
    public int OpenCount { get; private set; }
    public int InProgressCount { get; private set; }
    public int ClosedCount { get; private set; }
    public List<Ticket> RecentTickets { get; private set; } = [];

    public async Task OnGetAsync()
    {
        if (!IsAuthenticated)
        {
            return;
        }

        var query = _db.Tickets.AsNoTracking().AsQueryable();

        // کاربر عادی فقط تیکت‌های خودش را می‌بیند؛ کارشناس و مدیر همه را.
        if (!IsStaff)
        {
            query = query.Where(t => t.CreatedBy == UserName);
        }

        TotalCount = await query.CountAsync();
        OpenCount = await query.CountAsync(t => t.Status == TicketStatus.Open);
        InProgressCount = await query.CountAsync(t =>
            t.Status == TicketStatus.InProgress || t.Status == TicketStatus.WaitingForUser);
        ClosedCount = await query.CountAsync(t => t.Status == TicketStatus.Closed);

        RecentTickets = await query
            .Include(t => t.Replies)
            .OrderByDescending(t => t.UpdatedAt)
            .Take(5)
            .ToListAsync();
    }
}
