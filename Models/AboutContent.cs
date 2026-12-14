using System.ComponentModel.DataAnnotations;

namespace HeritageTrail.Models;

// Noi dung 6 muc con cua About us + thong tin trang Contact Us (FR-13 / UC16)
public class AboutContent
{
    public int Id { get; set; }

    [Required, StringLength(160)]
    public string Title { get; set; } = "About HeritageTrail";

    [Required]
    public string Introduction { get; set; } = string.Empty;

    // 6 muc con bat buoc cua About us: What we do, Our mission, Our team, Our achievements, Our supporters, Read About us
    public string? WhatWeDo { get; set; }

    [Required]
    public string Mission { get; set; } = string.Empty;

    public string? OurTeam { get; set; }
    public string? OurAchievements { get; set; }
    public string? OurSupporters { get; set; }
    public string? ReadAboutUs { get; set; }

    [Required]
    public string Vision { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Values { get; set; }

    [StringLength(2000)]
    public string? OriginStory { get; set; }

    // Thong tin trang Contact Us
    [StringLength(160)]
    public string? ContactEmail { get; set; }

    [StringLength(160)]
    public string? ContactPhone { get; set; }

    [StringLength(300)]
    public string? ContactAddress { get; set; }

    [StringLength(500)]
    public string? SocialLinks { get; set; }
}
