using Microsoft.EntityFrameworkCore;
using RazorPagesDemo.Models;

namespace RazorPagesDemo.Data;

// ============================================================================
// Session 20: Project DbContext; the bridge between the application and the SQLite database.
// Each DbSet represents a table in the database.
// ============================================================================
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // Products table (for the CRUD section, Sessions 20 to 25)
    public DbSet<Product> Products => Set<Product>();

    // Support requests table (for the multi-step form, Session 26)
    public DbSet<SupportRequest> SupportRequests => Set<SupportRequest>();
}
