using System.ComponentModel.DataAnnotations;

namespace TicketingSystem.InputModels;

// ============================================================================
// Session 4: Input model for the login form
// ============================================================================
public class LoginInputModel
{
    [Required(ErrorMessage = "نام کاربری را وارد کنید.")]
    [Display(Name = "نام کاربری")]
    public string UserName { get; set; } = string.Empty;

    [Required(ErrorMessage = "رمز عبور را وارد کنید.")]
    [DataType(DataType.Password)]
    [Display(Name = "رمز عبور")]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "مرا به خاطر بسپار")]
    public bool RememberMe { get; set; }
}
