using System.ComponentModel.DataAnnotations;

namespace HeritageTrail.Models;

public class GalleryImage
{
    public int Id { get; set; }

    [Required, StringLength(160)]
    public string Title { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    [Required, StringLength(500)]
    public string ImageUrl { get; set; } = string.Empty;

    public DateTime? TakenAt { get; set; }
    public int? HeritageSiteId { get; set; }
    public HeritageSite? HeritageSite { get; set; }
}
