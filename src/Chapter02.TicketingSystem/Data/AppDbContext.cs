using Microsoft.EntityFrameworkCore;
using TicketingSystem.Models;

namespace TicketingSystem.Data;

// ============================================================================
// جلسه ۲: DbContext پروژه تیکتینگ
// ============================================================================
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Ticket> Tickets => Set<Ticket>();
    public DbSet<TicketReply> TicketReplies => Set<TicketReply>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // رابطه یک‌به‌چند بین تیکت و پاسخ‌ها؛ با حذف تیکت، پاسخ‌هایش هم حذف می‌شوند.
        modelBuilder.Entity<Ticket>()
            .HasMany(t => t.Replies)
            .WithOne(r => r.Ticket)
            .HasForeignKey(r => r.TicketId)
            .OnDelete(DeleteBehavior.Cascade);

        // ایندکس برای سریع‌تر شدن جست‌وجو و فیلتر وضعیت
        modelBuilder.Entity<Ticket>()
            .HasIndex(t => t.Status);
    }
}
