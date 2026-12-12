using System.ComponentModel.DataAnnotations;

namespace HeritageTrail.ViewModels;

// Du lieu dang ky tai khoan gom thong tin ca nhan va nghe nghiep theo FR-01
public class RegisterViewModel
{
    [Required, StringLength(100)]
    [Display(Name = "Họ và tên")]
    public string FullName { get; set; } = "";

    [Required, EmailAddress]
    public string Email { get; set; } = "";

    [Phone, StringLength(25)]
    [Display(Name = "Số điện thoại")]
    public string? PhoneNumber { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Ngày sinh")]
    public DateTime? DateOfBirth { get; set; }

    [StringLength(120)]
    [Display(Name = "Nghề nghiệp")]
    public string? Occupation { get; set; }

    [StringLength(160)]
    [Display(Name = "Cơ quan / Tổ chức")]
    public string? Organization { get; set; }

    [StringLength(120)]
    [Display(Name = "Lĩnh vực di sản quan tâm")]
    public string? InterestArea { get; set; }

    [Required, DataType(DataType.Password), MinLength(8)]
    [Display(Name = "Mật khẩu")]
    public string Password { get; set; } = "";

    [Required, DataType(DataType.Password), Compare(nameof(Password))]
    [Display(Name = "Xác nhận mật khẩu")]
    public string ConfirmPassword { get; set; } = "";
}
