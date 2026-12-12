using System.ComponentModel.DataAnnotations;

namespace HeritageTrail.Models;

// Cac dia diem di san / van phong / trung tam trung bay khac gan voi to chuc (Other Heritage Locations)
public class OtherLocation
{
    public int Id { get; set; }

    [Required, StringLength(180)]
    public string Name { get; set; } = string.Empty;

    [StringLength(300)]
    public string? Address { get; set; }

    [StringLength(1000)]
    public string? Description { get; set; }

    [StringLength(500)]
    public string? ImageUrl { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
