using HeritageTrail.Data;
using HeritageTrail.Models;
using HeritageTrail.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net.Mail;

namespace HeritageTrail.Controllers;

// Quan ly danh sach, chi tiet di san, binh luan va moi ban be qua email
public class HeritageSitesController(ApplicationDbContext db, IEmailService emailService) : Controller
{
    // Danh sach di san co tim kiem, loc danh muc va phan trang phia server (9 muc/trang)
    public async Task<IActionResult> Index(string? search, int? categoryId, int page = 1)
    {
        const int pageSize = 9;
        if (page < 1) page = 1;

        var query = db.HeritageSites.Include(x => x.Category)
            .Where(x => x.IsPublished && !x.IsDeleted && x.Category != null && x.Category.IsActive);
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(x => x.Name.Contains(search) || x.ShortDescription.Contains(search) || x.Location.Contains(search));
        if (categoryId.HasValue) query = query.Where(x => x.CategoryId == categoryId);

        var totalCount = await query.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)pageSize));
        if (page > totalPages) page = totalPages;

        var items = await query.OrderBy(x => x.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        ViewBag.Categories = await db.Categories.Where(x => x.IsActive).OrderBy(x => x.Name).ToListAsync();
        ViewBag.OtherLocations = await db.OtherLocations.Where(x => x.IsActive).OrderBy(x => x.Name).ToListAsync();
        ViewBag.Search = search;
        ViewBag.CategoryId = categoryId;
        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = totalPages;
        ViewBag.TotalCount = totalCount;
        return View(items);
    }

    public async Task<IActionResult> Details(int id)
    {
        // Nap day du chi tiet di san, anh thu vien, binh luan va danh sach di san lien quan
        var site = await db.HeritageSites
            .Include(x => x.Category)
            .Include(x => x.Images)
            .Include(x => x.Comments).ThenInclude(x => x.User)
            .Include(x => x.RelatedSiteLinks).ThenInclude(r => r.RelatedSite).ThenInclude(rs => rs!.Category)
            .FirstOrDefaultAsync(x => x.Id == id && x.IsPublished && !x.IsDeleted
                && x.Category != null && x.Category.IsActive);
        return site is null ? NotFound() : View(site);
    }

    [Authorize]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddComment(int heritageSiteId, string content)
    {
        if (string.IsNullOrWhiteSpace(content) || content.Length > 1000)
            return RedirectToAction(nameof(Details), new { id = heritageSiteId });

        db.Comments.Add(new Comment
        {
            HeritageSiteId = heritageSiteId,
            Content = content.Trim(),
            UserId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value
        });
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id = heritageSiteId });
    }

    [Authorize]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EditComment(int id, string content)
    {
        var comment = await db.Comments.FindAsync(id);
        if (comment is null) return NotFound();

        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (!User.IsInRole("Admin") && comment.UserId != userId) return Forbid();
        if (string.IsNullOrWhiteSpace(content) || content.Length > 1000)
        {
            TempData["CommentError"] = "Comment cannot be empty and must be 1,000 characters or fewer.";
            return RedirectToAction(nameof(Details), new { id = comment.HeritageSiteId });
        }

        comment.Content = content.Trim();
        comment.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id = comment.HeritageSiteId });
    }

    [Authorize]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteComment(int id)
    {
        var comment = await db.Comments.FindAsync(id);
        if (comment is null) return NotFound();
        var isAdmin = User.IsInRole("Admin");
        if (!isAdmin && comment.UserId != User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value)
            return Forbid();
        var siteId = comment.HeritageSiteId;
        db.Comments.Remove(comment);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id = siteId });
    }

    // Moi ban be kham pha di san qua email (nhap 1 hoac nhieu email, luu log vao Invitations)
    [Authorize]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> InviteFriend(int heritageSiteId, string friendEmails, string? message)
    {
        var site = await db.HeritageSites.FirstOrDefaultAsync(x => x.Id == heritageSiteId && x.IsPublished && !x.IsDeleted);
        if (site is null) return NotFound();

        if (string.IsNullOrWhiteSpace(friendEmails))
        {
            TempData["InviteError"] = "Please enter at least one friend's email address.";
            return RedirectToAction(nameof(Details), new { id = heritageSiteId });
        }

        // Tach danh sach email theo dau phay, cham phay hoac xuong dong
        var rawEmails = friendEmails
            .Split([',', ';', '\n', '\r'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Take(10)
            .ToList();

        var validEmails = new List<string>();
        foreach (var email in rawEmails)
        {
            try
            {
                var addr = new MailAddress(email);
                if (addr.Address == email) validEmails.Add(email);
            }
            catch { /* Bo qua email khong dung dinh dang */ }
        }

        if (validEmails.Count == 0)
        {
            TempData["InviteError"] = "No valid email addresses were found.";
            return RedirectToAction(nameof(Details), new { id = heritageSiteId });
        }

        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value;
        var siteUrl = Url.Action(nameof(Details), "HeritageSites", new { id = site.Id }, Request.Scheme);
        var cleanMessage = string.IsNullOrWhiteSpace(message) ? null : message.Trim();
        int sentCount = 0;

        foreach (var email in validEmails)
        {
            var status = "Sent";
            try
            {
                var subject = $"[HeritageTrail] You're invited to explore: {site.Name}";
                var body = $"<p>You have been invited to explore <strong>{site.Name}</strong> ({site.Location}) on HeritageTrail.</p>"
                         + $"<p>{site.ShortDescription}</p>"
                         + (cleanMessage is not null ? $"<p><em>Message:</em> {cleanMessage}</p>" : "")
                         + $"<p><a href=\"{siteUrl}\">View full heritage site profile here</a></p>";
                await emailService.SendAsync(email, subject, body);
                sentCount++;
            }
            catch
            {
                status = "Failed";
            }

            db.Invitations.Add(new Invitation
            {
                UserId = userId,
                HeritageSiteId = site.Id,
                FriendEmail = email,
                Message = cleanMessage,
                Status = status,
                SentAt = DateTime.UtcNow
            });
        }

        await db.SaveChangesAsync();
        TempData["InviteSuccess"] = $"Recorded and sent invitations for \"{site.Name}\" to {sentCount}/{validEmails.Count} email(s).";
        return RedirectToAction(nameof(Details), new { id = heritageSiteId });
    }
}
