using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TicketingSystem.Data;
using TicketingSystem.Models;

namespace TicketingSystem.Pages.Tickets;

// ============================================================================
// جلسه ۵: فهرست تیکت‌ها همراه با جست‌وجو، فیلتر، صفحه‌بندی و کنترل دسترسی
//   - کاربر عادی فقط تیکت‌های خودش را می‌بیند.
//   - کارشناس و مدیر همه تیکت‌ها را می‌بینند.
//   - فیلترها با Query String و BindProperty(SupportsGet = true) دریافت می‌شوند.
//   - این صفحه از طریق Convention در Program.cs به TicketActivityFilter مجهز است.
// ============================================================================
public class IndexModel : BasePageModel
{
    private const int PageSize = 5;

    private readonly AppDbContext _db;

    public IndexModel(AppDbContext db)
    {
        _db = db;
    }

    // جلسه ۶: مقادیر فیلتر از Query String خوانده می‌شوند (SupportsGet = true)
    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    [BindProperty(SupportsGet = true)]
    public TicketStatus? Status { get; set; }

    [BindProperty(SupportsGet = true)]
    public TicketPriority? Priority { get; set; }

    [BindProperty(SupportsGet = true)]
    public int PageNumber { get; set; } = 1;

    public List<Ticket> Tickets { get; private set; } = [];
    public int TotalCount { get; private set; }
    public int TotalPages { get; private set; }

    public async Task OnGetAsync()
    {
        // ۱) شروع Query: همیشه AsNoTracking چون فقط خواندن است
        var query = _db.Tickets.AsNoTracking().AsQueryable();

        // ۲) محدودسازی بر اساس نقش: کاربر عادی فقط تیکت‌های خودش
        if (!IsStaff)
        {
            query = query.Where(t => t.CreatedBy == UserName);
        }

        // ۳) جست‌وجو در عنوان و توضیحات (و شماره تیکت اگر عدد وارد شود)
        if (!string.IsNullOrWhiteSpace(Search))
        {
            var term = Search.Trim();
            if (int.TryParse(term, out var ticketId))
            {
                query = query.Where(t =>
                    t.Id == ticketId ||
                    t.Title.Contains(term) ||
                    t.Description.Contains(term));
            }
            else
            {
                query = query.Where(t =>
                    t.Title.Contains(term) ||
                    t.Description.Contains(term));
            }
        }

        // ۴) فیلتر وضعیت و اولویت
        if (Status.HasValue)
        {
            query = query.Where(t => t.Status == Status.Value);
        }

        if (Priority.HasValue)
        {
            query = query.Where(t => t.Priority == Priority.Value);
        }

        // ۵) محاسبه تعداد کل و تعداد صفحات
        TotalCount = await query.CountAsync();
        TotalPages = (int)Math.Ceiling(TotalCount / (double)PageSize);

        // اگر شماره صفحه خارج از محدوده بود، اصلاح می‌کنیم.
        if (PageNumber < 1)
        {
            PageNumber = 1;
        }
        else if (TotalPages > 0 && PageNumber > TotalPages)
        {
            PageNumber = TotalPages;
        }

        // ۶) واکشی همان صفحه (Skip/Take)
        Tickets = await query
            .Include(t => t.Replies)
            .OrderByDescending(t => t.UpdatedAt)
            .Skip((PageNumber - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync();
    }
}
