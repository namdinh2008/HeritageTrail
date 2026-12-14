using System.ComponentModel.DataAnnotations;

namespace HeritageTrail.ViewModels;

// Du lieu dang ky tai khoan gom thong tin ca nhan va nghe nghiep theo FR-01
public class RegisterViewModel
{
    [Required, StringLength(100)]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = "";

    [Required, EmailAddress]
    public string Email { get; set; } = "";

    [Phone, StringLength(25)]
    [Display(Name = "Phone Number")]
    public string? PhoneNumber { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Date of Birth")]
    public DateTime? DateOfBirth { get; set; }

    [StringLength(120)]
    [Display(Name = "Occupation")]
    public string? Occupation { get; set; }

    [StringLength(160)]
    [Display(Name = "Organization / Institution")]
    public string? Organization { get; set; }

    [StringLength(120)]
    [Display(Name = "Heritage Interest Area")]
    public string? InterestArea { get; set; }

    [Required, DataType(DataType.Password), MinLength(8)]
    [Display(Name = "Password")]
    public string Password { get; set; } = "";

    [Required, DataType(DataType.Password), Compare(nameof(Password))]
    [Display(Name = "Confirm Password")]
    public string ConfirmPassword { get; set; } = "";
}
