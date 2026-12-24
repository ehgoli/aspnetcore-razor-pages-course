# جلسه ۲: مدل داده و EF Core با SQLite

## 🎯 هدف این جلسه
- طراحی موجودیت‌های `Ticket` و `TicketReply`
- تعریف `AppDbContext` و رابطه یک‌به‌چند با Cascade Delete
- ساخت دیتابیس با `EnsureCreated` و درج داده‌های نمونه

## 📚 ۱) Enumهای پروژه
در فایل `Models/TicketModels.cs` سه Enum داریم:

```csharp
public enum TicketStatus
{
    Open = 1,            // باز / جدید
    InProgress = 2,      // در حال بررسی
    WaitingForUser = 3,  // در انتظار پاسخ کاربر
    Closed = 4           // بسته شده
}

public enum TicketPriority { Low = 1, Medium = 2, High = 3, Critical = 4 }

public enum TicketCategory { Technical = 1, Financial = 2, Account = 3, General = 4 }
```

برای نمایش فارسی این Enumها در صفحات، یک Extension Method داریم:
```csharp
public static string ToPersian(this TicketStatus status) => status switch
{
    TicketStatus.Open => "باز",
    TicketStatus.InProgress => "در حال بررسی",
    TicketStatus.WaitingForUser => "در انتظار پاسخ کاربر",
    TicketStatus.Closed => "بسته شده",
    _ => status.ToString()
};
```
در Viewها به‌جای `@ticket.Status` از `@ticket.Status.ToPersian()` استفاده می‌کنیم.

## 📚 ۲) موجودیت Ticket
```csharp
public class Ticket
{
    public int Id { get; set; }

    [Required, StringLength(120, MinimumLength = 5)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(2000, MinimumLength = 10)]
    public string Description { get; set; } = string.Empty;

    public TicketCategory Category { get; set; } = TicketCategory.Technical;
    public TicketPriority Priority { get; set; } = TicketPriority.Medium;
    public TicketStatus Status { get; set; } = TicketStatus.Open;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;

    // نام کاربری ثبت‌کننده (برای کنترل مالکیت)
    public string CreatedBy { get; set; } = string.Empty;

    // نام نمایشی ثبت‌کننده (برای نمایش)
    public string CreatedByName { get; set; } = string.Empty;

    // کارشناس ارجاع‌شده (اختیاری)
    public string? AssignedTo { get; set; }

    public List<TicketReply> Replies { get; set; } = [];
}
```

## 📚 ۳) موجودیت TicketReply
```csharp
public class TicketReply
{
    public int Id { get; set; }
    public int TicketId { get; set; }        // کلید خارجی به Ticket
    public Ticket? Ticket { get; set; }

    [Required, StringLength(1500, MinimumLength = 2)]
    public string Message { get; set; } = string.Empty;

    public string Author { get; set; } = string.Empty;          // نام نمایشی نویسنده
    public string AuthorUserName { get; set; } = string.Empty;  // نام کاربری نویسنده

    // یادداشت داخلی فقط برای Admin و Agent نمایش داده می‌شود
    public bool IsInternalNote { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
```

## 📚 ۴) DbContext
فایل `Data/AppDbContext.cs`:
```csharp
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Ticket> Tickets => Set<Ticket>();
    public DbSet<TicketReply> TicketReplies => Set<TicketReply>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // رابطه یک‌به‌چند: با حذف تیکت، پاسخ‌هایش هم حذف می‌شوند
        modelBuilder.Entity<Ticket>()
            .HasMany(t => t.Replies)
            .WithOne(r => r.Ticket)
            .HasForeignKey(r => r.TicketId)
            .OnDelete(DeleteBehavior.Cascade);

        // ایندکس برای فیلتر سریع‌تر وضعیت
        modelBuilder.Entity<Ticket>().HasIndex(t => t.Status);
    }
}
```

## 📚 ۵) پیکربندی و ساخت دیتابیس
Connection String در `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=ticketing.db"
  }
}
```

ثبت سرویس در `Program.cs`:
```csharp
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));
```

و بعد از ساخت برنامه:
```csharp
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();   // ساخت جدول‌ها در صورت نبودن
    DbInitializer.Seed(db);       // درج ۶ تیکت نمونه در اولین اجرا
}
```
- `EnsureCreated()` جدول‌ها را از روی مدل‌ها می‌سازد. در پروژه واقعی از **Migrations** استفاده کنید.
- `DbInitializer.Seed` اگر از قبل تیکتی وجود داشته باشد کاری انجام نمی‌دهد، پس داده‌های نمونه فقط یک بار درج می‌شوند.

## 📂 فایل‌های این جلسه
- [Models/TicketModels.cs](../../src/Chapter02.TicketingSystem/Models/TicketModels.cs)
- [Data/AppDbContext.cs](../../src/Chapter02.TicketingSystem/Data/AppDbContext.cs)
- [Data/DbInitializer.cs](../../src/Chapter02.TicketingSystem/Data/DbInitializer.cs)
- [appsettings.json](../../src/Chapter02.TicketingSystem/appsettings.json)
- [Program.cs](../../src/Chapter02.TicketingSystem/Program.cs)

## ✅ خلاصه
- هر تیکت چند پاسخ دارد (رابطه یک‌به‌چند) و با حذف تیکت، پاسخ‌ها هم Cascade می‌شوند.
- Enumها برای وضعیت، اولویت و دسته‌بندی استفاده می‌شوند و با `ToPersian()` نمایش داده می‌شوند.
- `EnsureCreated` + `Seed` دیتابیس را در اولین اجرا آماده می‌کند.
