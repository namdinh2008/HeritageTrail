using System.ComponentModel.DataAnnotations;

namespace HeritageTrail.Models;

public enum QueryStatus { New, Replied }

public class ContactQuery
{
    public int Id { get; set; }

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
}
