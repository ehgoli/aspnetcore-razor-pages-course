using RazorPagesDemo.Models;

namespace RazorPagesDemo.Data;

// ============================================================================
// Session 20: Insert sample data on the first run of the application
// ============================================================================
public static class DbInitializer
{
    public static void Seed(AppDbContext db)
    {
        // If a product has already been inserted, we are done.
        if (db.Products.Any())
        {
            return;
        }

        var now = DateTime.Now;

        db.Products.AddRange(
            new Product
            {
                Name = "لپ‌تاپ ۱۴ اینچی",
                Category = "کالای دیجیتال",
                Price = 45_000_000,
                Stock = 8,
                Description = "لپ‌تاپ میان‌رده مناسب برنامه‌نویسی و کارهای روزمره.",
                CreatedAt = now.AddDays(-1)
            },
            new Product
            {
                Name = "ماوس بی‌سیم",
                Category = "کالای دیجیتال",
                Price = 1_250_000,
                Stock = 40,
                Description = "ماوس بی‌سیم با باتری شارژی و دکمه‌های سایلنت.",
                CreatedAt = now.AddDays(-2)
            },
            new Product
            {
                Name = "کیبورد مکانیکی",
                Category = "کالای دیجیتال",
                Price = 3_800_000,
                Stock = 15,
                Description = "کیبورد مکانیکی با سوییچ‌های آبی و نورپردازی RGB.",
                CreatedAt = now.AddDays(-3)
            },
            new Product
            {
                Name = "کتاب آموزش Razor Pages",
                Category = "کتاب",
                Price = 850_000,
                Stock = 25,
                Description = "راهنمای کاربردی مدل برنامه‌نویسی Razor Pages در ASP.NET Core.",
                CreatedAt = now.AddDays(-4)
            },
            new Product
            {
                Name = "کتاب اصول معماری نرم‌افزار",
                Category = "کتاب",
                Price = 1_100_000,
                Stock = 12,
                Description = "مروری بر الگوهای طراحی و معماری پروژه‌های نرم‌افزاری.",
                CreatedAt = now.AddDays(-5)
            },
            new Product
            {
                Name = "هدفون استودیویی",
                Category = "صوتی",
                Price = 6_500_000,
                Stock = 5,
                Description = "هدفون حرفه‌ای با صدای شفاف برای ضبط و ویرایش صدا.",
                CreatedAt = now.AddDays(-6)
            },
            new Product
            {
                Name = "میکروفون یقه‌ای",
                Category = "صوتی",
                Price = 1_900_000,
                Stock = 0,
                Description = "میکروفون کوچک با کیفیت مناسب برای ضبط آموزشی.",
                CreatedAt = now.AddDays(-7)
            },
            new Product
            {
                Name = "پایه نگهدارنده لپ‌تاپ",
                Category = "لوازم جانبی",
                Price = 950_000,
                Stock = 30,
                Description = "پایه آلومینیومی قابل تنظیم برای بهبود ارگونومی کار با لپ‌تاپ.",
                CreatedAt = now.AddDays(-8)
            });

        db.SaveChanges();
    }
}
