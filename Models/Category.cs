using System.ComponentModel.DataAnnotations;

namespace HeritageTrail.Models;

public class Category
{
    public int Id { get; set; }

    [Required, StringLength(80)]
    public string Name { get; set; } = string.Empty;

    [StringLength(300)]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<HeritageSite> HeritageSites { get; set; } = new List<HeritageSite>();
    public ICollection<Event> Events { get; set; } = new List<Event>();
}
