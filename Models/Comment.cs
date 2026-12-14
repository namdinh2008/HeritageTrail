using System.ComponentModel.DataAnnotations;

namespace HeritageTrail.Models;

public class Comment
{
    public int Id { get; set; }

    [Required, StringLength(1000)]
    public string Content { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    public int HeritageSiteId { get; set; }
    public HeritageSite? HeritageSite { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }
}
