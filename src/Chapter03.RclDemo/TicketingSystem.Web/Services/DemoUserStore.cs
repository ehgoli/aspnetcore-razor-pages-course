namespace TicketingSystem.Services;

// اطلاعات یک کاربر نمونه (فقط برای آموزش؛ در پروژه واقعی از Identity استفاده کنید)
public record DemoUser(string UserName, string Password, string DisplayName, string Role);

// ============================================================================
// جلسه ۴: کاربران نمونه پروژه با سه نقش Admin (مدیر)، Agent (کارشناس) و User (کاربر)
// ============================================================================
public class DemoUserStore
{
    private static readonly DemoUser[] Users =
    [
        new("admin", "Admin@123", "مدیر سیستم", "Admin"),
        new("agent", "Agent@123", "کارشناس پشتیبانی", "Agent"),
        new("user", "User@123", "سارا محمدی", "User"),
        new("reza", "Reza@123", "رضا احمدی", "User")
    ];

    public DemoUser? Validate(string userName, string password)
    {
        return Users.FirstOrDefault(u =>
            string.Equals(u.UserName, userName.Trim(), StringComparison.OrdinalIgnoreCase) &&
            u.Password == password);
    }
}
