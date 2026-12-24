namespace RazorPagesDemo.Services;

// اطلاعات یک کاربر نمونه
public record DemoUser(string UserName, string Password, string DisplayName, string Role);

// ============================================================================
// جلسه ۳۱: یک مخزن ساده و نمونه برای کاربران (فقط جنبه آموزشی دارد!)
// در پروژه واقعی از ASP.NET Core Identity و رمزهای هش‌شده استفاده کنید.
// ============================================================================
public class DemoUserStore
{
    // برای سادگی، کاربران در حافظه تعریف شده‌اند.
    private static readonly DemoUser[] Users =
    [
        new("admin", "Admin@123", "مدیر سایت", "Admin"),
        new("user", "User@123", "کاربر نمونه", "User")
    ];

    // جلسه ۱۸: نام‌های کاربری رزرو‌شده برای دموی PageRemote
    private static readonly string[] ReservedUserNames = ["admin", "user", "test", "support"];

    public DemoUser? Validate(string userName, string password)
    {
        return Users.FirstOrDefault(u =>
            string.Equals(u.UserName, userName.Trim(), StringComparison.OrdinalIgnoreCase) &&
            u.Password == password);
    }

    public bool IsUserNameTaken(string userName)
    {
        return ReservedUserNames.Contains(userName.Trim(), StringComparer.OrdinalIgnoreCase);
    }
}
