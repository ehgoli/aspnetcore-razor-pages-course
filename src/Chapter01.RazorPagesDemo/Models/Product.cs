using System.ComponentModel.DataAnnotations;

namespace RazorPagesDemo.Models;

// ============================================================================
// Session 20: Product entity for the CRUD section (Create, Read, Update, Delete)
// DataAnnotations attributes are used both for server-side validation and
// to automatically generate client-side validation messages (jQuery Validation).
// ============================================================================
public class Product
{
    public int Id { get; set; }

    [Required(ErrorMessage = "نام محصول را وارد کنید.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "نام محصول باید بین ۲ تا ۱۰۰ کاراکتر باشد.")]
    [Display(Name = "نام محصول")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "دسته‌بندی را وارد کنید.")]
    [StringLength(50, ErrorMessage = "نام دسته‌بندی حداکثر ۵۰ کاراکتر است.")]
    [Display(Name = "دسته‌بندی")]
    public string Category { get; set; } = string.Empty;

    // Price is in Rials and of type long for full compatibility with SQLite.
    [Range(1000, 1000000000, ErrorMessage = "قیمت باید بین ۱٬۰۰۰ تا ۱٬۰۰۰٬۰۰۰٬۰۰۰ ریال باشد.")]
    [Display(Name = "قیمت (ریال)")]
    public long Price { get; set; }

    [Range(0, 100000, ErrorMessage = "موجودی نمی‌تواند منفی باشد.")]
    [Display(Name = "موجودی")]
    public int Stock { get; set; }

    [StringLength(500, ErrorMessage = "توضیحات حداکثر ۵۰۰ کاراکتر است.")]
    [Display(Name = "توضیحات")]
    public string? Description { get; set; }

    [Display(Name = "تاریخ ثبت")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
