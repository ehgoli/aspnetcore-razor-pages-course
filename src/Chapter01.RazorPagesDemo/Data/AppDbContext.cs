using Microsoft.EntityFrameworkCore;
using RazorPagesDemo.Models;

namespace RazorPagesDemo.Data;

// ============================================================================
// جلسه ۲۰: DbContext پروژه؛ پل ارتباطی برنامه با دیتابیس SQLite.
// هر DbSet نشان‌دهنده یک جدول در دیتابیس است.
// ============================================================================
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // جدول محصولات (برای بخش CRUD، جلسات ۲۰ تا ۲۵)
    public DbSet<Product> Products => Set<Product>();

    // جدول درخواست‌های پشتیبانی (برای فرم چندمرحله‌ای، جلسه ۲۶)
    public DbSet<SupportRequest> SupportRequests => Set<SupportRequest>();
}
