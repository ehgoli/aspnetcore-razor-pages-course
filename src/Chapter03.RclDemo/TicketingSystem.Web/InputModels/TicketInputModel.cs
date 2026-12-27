using System.ComponentModel.DataAnnotations;
using TicketingSystem.Models;

namespace TicketingSystem.InputModels;

// ============================================================================
// Sessions 7 and 8: Input model for the ticket creation and edit forms
// Using an Input Model instead of binding directly to the Ticket entity ensures
// that only allowed fields are received from the user (prevents Overposting).
// ============================================================================
public class TicketInputModel
{
    [Required(ErrorMessage = "عنوان تیکت را وارد کنید.")]
    [StringLength(120, MinimumLength = 5, ErrorMessage = "عنوان باید بین ۵ تا ۱۲۰ کاراکتر باشد.")]
    [Display(Name = "عنوان تیکت")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "شرح مشکل را وارد کنید.")]
    [StringLength(2000, MinimumLength = 10, ErrorMessage = "شرح مشکل باید بین ۱۰ تا ۲۰۰۰ کاراکتر باشد.")]
    [Display(Name = "شرح مشکل")]
    public string Description { get; set; } = string.Empty;

    [Display(Name = "دسته‌بندی")]
    public TicketCategory Category { get; set; } = TicketCategory.Technical;

    [Display(Name = "اولویت")]
    public TicketPriority Priority { get; set; } = TicketPriority.Medium;
}
