using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace HeritageTrail.Models;

public class ApplicationUser : IdentityUser
{
    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [StringLength(250)]
    public string? Address { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
