using System.ComponentModel.DataAnnotations;

namespace HeritageTrail.Models;

public enum EventStatus { Draft, Published, Cancelled }

public class Event
{
    public int Id { get; set; }

    [Required, StringLength(160)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    [StringLength(180)]
    public string Location { get; set; } = string.Empty;

    public DateTime StartAt { get; set; }
    public DateTime? EndAt { get; set; }

    [StringLength(500)]
    public string? ImageUrl { get; set; }

    public bool IsFeatured { get; set; }
    public EventStatus Status { get; set; } = EventStatus.Draft;

    public ICollection<EventInterest> Interests { get; set; } = new List<EventInterest>();
}
