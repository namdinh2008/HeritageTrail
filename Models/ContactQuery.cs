using System.ComponentModel.DataAnnotations;

namespace HeritageTrail.Models;

public enum QueryStatus { New, Replied }

// Cau hoi / Lien he cua nguoi dung va phan hoi chinh thuc tu Admin (FR-09 / UC10 / UC20)
public class ContactQuery
{
    public int Id { get; set; }

    // Gan UserId neu nguoi gui da dang nhap de xem lai trong My Queries
    public string? UserId { get; set; }
    public ApplicationUser? User { get; set; }

    [Required, StringLength(120)]
    public string SenderName { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(160)]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(160)]
    public string Subject { get; set; } = string.Empty;

    [Required, StringLength(3000)]
    public string Message { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public QueryStatus Status { get; set; } = QueryStatus.New;

    // Noi dung tra loi cua Admin
    [StringLength(3000)]
    public string? ReplyContent { get; set; }

    [StringLength(120)]
    public string? RepliedBy { get; set; }

    public DateTime? RepliedAt { get; set; }
}
