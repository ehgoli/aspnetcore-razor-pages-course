using TicketingSystem.Models;

namespace TicketingSystem.Data;

// ============================================================================
// Session 2: Seed data so the project can be tested right from the start
// ============================================================================
public static class DbInitializer
{
    public static void Seed(AppDbContext db)
    {
        if (db.Tickets.Any())
        {
            return;
        }

        var now = DateTime.Now;

        db.Tickets.AddRange(
            new Ticket
            {
                Title = "خطا در ثبت سفارش",
                Description = "هنگام نهایی کردن سفارش، پس از کلیک روی دکمه پرداخت پیام خطای سرور نمایش داده می‌شود و سفارش ثبت نمی‌شود.",
                Category = TicketCategory.Technical,
                Priority = TicketPriority.High,
                Status = TicketStatus.InProgress,
                CreatedBy = "user",
                CreatedByName = "سارا محمدی",
                AssignedTo = "agent",
                CreatedAt = now.AddDays(-3),
                UpdatedAt = now.AddHours(-1),
                Replies =
                [
                    new TicketReply
                    {
                        Message = "سلام، مشکل را بررسی کردم. لطفاً شماره سفارش و ساعت دقیق تلاش برای پرداخت را ارسال کنید.",
                        Author = "کارشناس پشتیبانی",
                        AuthorUserName = "agent",
                        CreatedAt = now.AddDays(-2).AddHours(-4)
                    },
                    new TicketReply
                    {
                        Message = "سفارش شماره ۱۰۲۴، ساعت ۱۴:۲۰ امروز. دوباره هم امتحان کردم ولی همان خطا را داد.",
                        Author = "سارا محمدی",
                        AuthorUserName = "user",
                        CreatedAt = now.AddDays(-2).AddHours(-1)
                    },
                    new TicketReply
                    {
                        Message = "یادداشت داخلی: احتمالاً مشکل از درگاه پرداخت است؛ با تیم فنی هماهنگ شود.",
                        Author = "کارشناس پشتیبانی",
                        AuthorUserName = "agent",
                        IsInternalNote = true,
                        CreatedAt = now.AddHours(-1)
                    }
                ]
            },
            new Ticket
            {
                Title = "سؤال درباره فاکتور خرید",
                Description = "برای فاکتور خرید ماه گذشته، شماره اقتصادی شرکت درج نشده است. لطفاً فاکتور اصلاح‌شده ارسال شود.",
                Category = TicketCategory.Financial,
                Priority = TicketPriority.Medium,
                Status = TicketStatus.WaitingForUser,
                CreatedBy = "user",
                CreatedByName = "سارا محمدی",
                AssignedTo = "agent",
                CreatedAt = now.AddDays(-2),
                UpdatedAt = now.AddHours(-5),
                Replies =
                [
                    new TicketReply
                    {
                        Message = "سلام، فاکتور اصلاح‌شده آماده شد. آیا شماره اقتصادی جدیدی دارید یا همان شماره قبلی درج شود؟",
                        Author = "کارشناس پشتیبانی",
                        AuthorUserName = "agent",
                        CreatedAt = now.AddHours(-5)
                    }
                ]
            },
            new Ticket
            {
                Title = "مشکل ورود به حساب کاربری",
                Description = "بعد از تغییر رمز عبور، دیگر نمی‌توانم وارد حساب کاربری خود شوم و پیام «رمز اشتباه است» نمایش داده می‌شود.",
                Category = TicketCategory.Account,
                Priority = TicketPriority.Critical,
                Status = TicketStatus.Open,
                CreatedBy = "reza",
                CreatedByName = "رضا احمدی",
                CreatedAt = now.AddHours(-6),
                UpdatedAt = now.AddHours(-6)
            },
            new Ticket
            {
                Title = "درخواست تغییر ایمیل حساب",
                Description = "لطفاً ایمیل حساب کاربری من به ایمیل جدید تغییر داده شود. ایمیل قبلی دیگر در دسترس نیست.",
                Category = TicketCategory.Account,
                Priority = TicketPriority.Low,
                Status = TicketStatus.Closed,
                CreatedBy = "reza",
                CreatedByName = "رضا احمدی",
                AssignedTo = "agent",
                CreatedAt = now.AddDays(-10),
                UpdatedAt = now.AddDays(-8),
                Replies =
                [
                    new TicketReply
                    {
                        Message = "ایمیل حساب کاربری با موفقیت تغییر داده شد.",
                        Author = "کارشناس پشتیبانی",
                        AuthorUserName = "agent",
                        CreatedAt = now.AddDays(-8)
                    },
                    new TicketReply
                    {
                        Message = "ممنون از پیگیری شما. مشکل حل شد.",
                        Author = "رضا احمدی",
                        AuthorUserName = "reza",
                        CreatedAt = now.AddDays(-8).AddHours(1)
                    }
                ]
            },
            new Ticket
            {
                Title = "پیشنهاد بهبود پنل کاربری",
                Description = "پیشنهاد می‌کنم در پنل کاربری بخشی برای مشاهده سابقه سفارش‌ها و وضعیت ارسال اضافه شود.",
                Category = TicketCategory.General,
                Priority = TicketPriority.Low,
                Status = TicketStatus.Open,
                CreatedBy = "user",
                CreatedByName = "سارا محمدی",
                CreatedAt = now.AddDays(-1),
                UpdatedAt = now.AddDays(-1)
            },
            new Ticket
            {
                Title = "پرداخت ناموفق و کسر وجه",
                Description = "مبلغ سفارش از حساب من کسر شده اما وضعیت سفارش «پرداخت ناموفق» است. لطفاً بررسی و مبلغ برگشت داده شود.",
                Category = TicketCategory.Financial,
                Priority = TicketPriority.High,
                Status = TicketStatus.InProgress,
                CreatedBy = "reza",
                CreatedByName = "رضا احمدی",
                AssignedTo = "admin",
                CreatedAt = now.AddHours(-12),
                UpdatedAt = now.AddHours(-2),
                Replies =
                [
                    new TicketReply
                    {
                        Message = "سلام، تراکنش شما در حال بررسی است. نتیجه حداکثر تا ۲۴ ساعت آینده اعلام می‌شود.",
                        Author = "مدیر سیستم",
                        AuthorUserName = "admin",
                        CreatedAt = now.AddHours(-2)
                    }
                ]
            });

        db.SaveChanges();
    }
}
