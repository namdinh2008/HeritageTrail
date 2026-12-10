using System.ComponentModel.DataAnnotations;

namespace HeritageTrail.Models;

public class AboutContent
{
    public int Id { get; set; }

    [Required, StringLength(160)]
    public string Title { get; set; } = "Về HeritageTrail";

    [Required]
    public string Introduction { get; set; } = string.Empty;

    [Required]
    public string Mission { get; set; } = string.Empty;

    [Required]
    public string Vision { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Values { get; set; }

    [StringLength(2000)]
    public string? OriginStory { get; set; }

    [StringLength(160)]
    public string? ContactEmail { get; set; }

    [StringLength(160)]
    public string? ContactPhone { get; set; }

    [StringLength(500)]
    public string? SocialLinks { get; set; }
}
