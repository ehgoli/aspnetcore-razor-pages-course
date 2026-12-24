using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RazorPagesDemo.Data;
using RazorPagesDemo.Models;

namespace RazorPagesDemo.Pages.Requests;

// ============================================================================
// جلسه ۲۶ (تکمیلی): نمایش درخواست‌های ثبت‌شده
// این صفحه در Program.cs از طریق Convention به AuthorizeFilter و PageAuditFilter
// مجهز شده است (جلسات ۲۸ تا ۳۱).
// ============================================================================
public class IndexModel : PageModel
{
    private readonly AppDbContext _db;

    public IndexModel(AppDbContext db)
    {
        _db = db;
    }

    public List<SupportRequest> Requests { get; private set; } = [];

    public async Task OnGetAsync()
    {
        Requests = await _db.SupportRequests
            .AsNoTracking()
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }
}
