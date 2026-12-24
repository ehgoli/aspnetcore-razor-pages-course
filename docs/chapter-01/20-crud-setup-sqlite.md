# جلسه ۲۰: پیاده‌سازی عملیات CRUD؛ پیکربندی پروژه و افزودن SQLite

## 🎯 هدف این جلسه
- اتصال پروژه به SQLite با EF Core
- ساخت DbContext، مدل محصول و داده‌های اولیه

## 🛠️ ۱) افزودن پکیج EF Core SQLite
در فایل `RazorPagesDemo.csproj`:
```xml
<ItemGroup>
  <PackageReference Include="Microsoft.EntityFrameworkCore.Sqlite" Version="10.0.16" />
</ItemGroup>
```
یا با CLI:
```bash
dotnet add package Microsoft.EntityFrameworkCore.Sqlite --version 10.0.16
```

## 🛠️ ۲) Connection String در appsettings.json
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=razorpagesdemo.db"
  }
}
```
فایل `razorpagesdemo.db` کنار پروژه ساخته می‌شود (در `.gitignore` قرار دارد و در گیت commit نمی‌شود).

## 🛠️ ۳) ثبت DbContext در Program.cs
```csharp
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));
```

## 🛠️ ۴) مدل Product
```csharp
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public long Price { get; set; }          // قیمت به ریال (long برای سازگاری با SQLite)
    public int Stock { get; set; }
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
```
همراه با DataAnnotations برای اعتبارسنجی (جلسه ۱۷).

## 🛠️ ۵) DbContext
فایل `Data/AppDbContext.cs`:
```csharp
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<SupportRequest> SupportRequests => Set<SupportRequest>();
}
```

## 🛠️ ۶) ساخت دیتابیس و داده اولیه
در ابتدای اجرای برنامه در `Program.cs`:
```csharp
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
    DbInitializer.Seed(db);   // درج ۸ محصول نمونه در اولین اجرا
}
```
- `EnsureCreated()` دیتابیس و جدول‌ها را اگر وجود نداشته باشند می‌سازد.
- در پروژه‌های واقعی بهتر است از **Migrations** (`dotnet ef migrations add ...` و `Database.Migrate()`) استفاده کنید؛ برای سادگی این دوره از `EnsureCreated` استفاده شده است.

## 📂 فایل‌های این جلسه
- [RazorPagesDemo.csproj](../../src/Chapter01.RazorPagesDemo/RazorPagesDemo.csproj)
- [appsettings.json](../../src/Chapter01.RazorPagesDemo/appsettings.json)
- [Program.cs](../../src/Chapter01.RazorPagesDemo/Program.cs)
- [Models/Product.cs](../../src/Chapter01.RazorPagesDemo/Models/Product.cs)
- [Data/AppDbContext.cs](../../src/Chapter01.RazorPagesDemo/Data/AppDbContext.cs)
- [Data/DbInitializer.cs](../../src/Chapter01.RazorPagesDemo/Data/DbInitializer.cs)

## ✅ خلاصه
- با `Microsoft.EntityFrameworkCore.Sqlite` و `UseSqlite` به SQLite وصل می‌شویم.
- `DbContext` جدول‌ها را تعریف می‌کند و `EnsureCreated` + `Seed` دیتابیس را آماده می‌کنند.
- در پروژه واقعی Migrations را جایگزین EnsureCreated کنید.
