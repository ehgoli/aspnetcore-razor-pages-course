namespace TicketingSystem.Services;

// Information for a demo user (for training only; use Identity in a real project)
public record DemoUser(string UserName, string Password, string DisplayName, string Role);

// ============================================================================
// Session 4: Demo project users with three roles: Admin (administrator), Agent (support agent), and User (regular user)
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
