using System.ComponentModel.DataAnnotations;

namespace HeritageTrail.Models;

// Luu lich su gui email moi ban be kham pha di san (FR-08 / UC09)
public class Invitation
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }

    public int HeritageSiteId { get; set; }
    public HeritageSite? HeritageSite { get; set; }

    [Required, EmailAddress, StringLength(160)]
    public string FriendEmail { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Message { get; set; }

    [StringLength(20)]
    public string Status { get; set; } = "Sent"; // Sent | Failed

    public DateTime SentAt { get; set; } = DateTime.UtcNow;
}
