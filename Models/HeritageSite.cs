using System.ComponentModel.DataAnnotations;

namespace HeritageTrail.Models;

// Thuc the Di san lich su, van hoa (du 5 truong bat buoc theo de eProject + soft delete)
public class HeritageSite
{
    public int Id { get; set; }

    [Required, StringLength(160)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(500)]
    public string ShortDescription { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    // Lich su hinh thanh va dien bien cua di san (Historical Background)
    public string? HistoricalBackground { get; set; }

    // Dac trung kien truc va gia tri y nghia (Architecture and Significance)
    public string? ArchitectureSignificance { get; set; }

    [StringLength(180)]
    public string Location { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Address { get; set; }

    [StringLength(500)]
    public string? MainImageUrl { get; set; }

    [StringLength(500)]
    public string? GoogleMapsUrl { get; set; }

    [Range(-90, 90)]
    public double? Latitude { get; set; }

    [Range(-180, 180)]
    public double? Longitude { get; set; }

    public bool IsFeatured { get; set; }

    public bool IsPublished { get; set; } = true;

    // Xoa mem (soft delete): an khoi giao dien cong khai nhung giu toan ven du lieu
    public bool IsDeleted { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    public ICollection<GalleryImage> Images { get; set; } = new List<GalleryImage>();

    // Danh sach lien ket den cac di san lien quan (Related Heritage Sites)
    public ICollection<HeritageSiteRelation> RelatedSiteLinks { get; set; } = new List<HeritageSiteRelation>();
}
