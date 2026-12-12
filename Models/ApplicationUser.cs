using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace HeritageTrail.Models;

// Nguoi dung he thong (mo rong IdentityUser them thong tin ca nhan & nghe nghiep theo FR-01)
public class ApplicationUser : IdentityUser
{
    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [StringLength(250)]
    public string? Address { get; set; }

    public DateTime? DateOfBirth { get; set; }

    [StringLength(120)]
    public string? Occupation { get; set; }

    [StringLength(160)]
    public string? Organization { get; set; }

    [StringLength(120)]
    public string? InterestArea { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
