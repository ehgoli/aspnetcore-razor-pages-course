namespace RazorPagesDemo.Services;

// Information for a sample user
public record DemoUser(string UserName, string Password, string DisplayName, string Role);

// ============================================================================
// Session 31: A simple sample user store (for educational purposes only!)
// In a real project, use ASP.NET Core Identity and hashed passwords.
// ============================================================================
public class DemoUserStore
{
    // For simplicity, users are defined in memory.
    private static readonly DemoUser[] Users =
    [
        new("admin", "Admin@123", "مدیر سایت", "Admin"),
        new("user", "User@123", "کاربر نمونه", "User")
    ];

    // Session 18: Reserved usernames for the PageRemote demo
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
