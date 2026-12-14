using HeritageTrail.Data;
using HeritageTrail.Models;
using HeritageTrail.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HeritageTrail.Controllers;

// Khu vuc quan tri (chi tai khoan role Admin duoc truy cap)
[Authorize(Roles = "Admin")]
public class AdminController(ApplicationDbContext db, IImageStorageService imageStorage, IEmailService emailService) : Controller
{
    public async Task<IActionResult> Index()
    {
        ViewBag.SiteCount = await db.HeritageSites.CountAsync(x => !x.IsDeleted);
        ViewBag.EventCount = await db.Events.CountAsync(x => x.Status != EventStatus.Deleted);
        ViewBag.NewQueryCount = await db.ContactQueries.CountAsync(x => x.Status == QueryStatus.New);
        ViewBag.UserCount = await db.Users.CountAsync();
        ViewBag.RecentSites = await db.HeritageSites
            .Where(x => !x.IsDeleted)
            .OrderByDescending(x => x.CreatedAt).Take(5).ToListAsync();
        return View();
    }

    public async Task<IActionResult> Sites() =>
        View(await db.HeritageSites
            .Include(x => x.Category)
            .Where(x => !x.IsDeleted)
            .OrderBy(x => x.Name).ToListAsync());

    [HttpGet]
    public async Task<IActionResult> CreateSite()
    {
        ViewBag.Categories = await db.Categories.Where(x => x.IsActive).OrderBy(x => x.Name).ToListAsync();
        ViewBag.AllSites = await db.HeritageSites.Where(x => !x.IsDeleted).OrderBy(x => x.Name).ToListAsync();
        return View(new HeritageSite());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateSite(HeritageSite model, int[]? relatedSiteIds, IFormFile? imageFile)
    {
        if (model.Latitude.HasValue != model.Longitude.HasValue)
            ModelState.AddModelError(nameof(model.Latitude), "Please enter both latitude and longitude.");

        // Neu khong nhap Description rieng thi tu dong ghep tu Lich su + Kien truc de bao toan rang buoc Required
        if (string.IsNullOrWhiteSpace(model.Description))
        {
            model.Description = string.Join("\n\n", new[] { model.HistoricalBackground, model.ArchitectureSignificance }
                .Where(s => !string.IsNullOrWhiteSpace(s)));
            ModelState.Remove(nameof(model.Description));
        }

        // Xu ly upload anh dai dien neu admin chon file
        if (imageFile is not null && imageFile.Length > 0)
        {
            try
            {
                model.MainImageUrl = await imageStorage.SaveAsync(imageFile, "sites");
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("", ex.Message);
            }
        }

        if (!ModelState.IsValid)
        {
            ViewBag.Categories = await db.Categories.Where(x => x.IsActive).OrderBy(x => x.Name).ToListAsync();
            ViewBag.AllSites = await db.HeritageSites.Where(x => !x.IsDeleted).OrderBy(x => x.Name).ToListAsync();
            return View(model);
        }

        db.HeritageSites.Add(model);
        await db.SaveChangesAsync();

        // Luu lien ket di san lien quan (2 chieu)
        if (relatedSiteIds is { Length: > 0 })
        {
            await SyncRelatedSitesAsync(model.Id, relatedSiteIds);
        }

        TempData["Success"] = $"Added heritage site \"{model.Name}\".";
        return RedirectToAction(nameof(Sites));
    }

    [HttpGet]
    public async Task<IActionResult> EditSite(int id)
    {
        var site = await db.HeritageSites
            .Include(x => x.RelatedSiteLinks)
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
        if (site is null) return NotFound();

        ViewBag.Categories = await db.Categories.Where(x => x.IsActive).OrderBy(x => x.Name).ToListAsync();
        ViewBag.AllSites = await db.HeritageSites.Where(x => !x.IsDeleted && x.Id != id).OrderBy(x => x.Name).ToListAsync();
        ViewBag.SelectedRelatedIds = site.RelatedSiteLinks.Select(r => r.RelatedSiteId).ToHashSet();
        return View(site);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EditSite(int id, HeritageSite model, int[]? relatedSiteIds, IFormFile? imageFile)
    {
        if (id != model.Id) return BadRequest();
        var existing = await db.HeritageSites.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
        if (existing is null) return NotFound();

        if (model.Latitude.HasValue != model.Longitude.HasValue)
            ModelState.AddModelError(nameof(model.Latitude), "Please enter both latitude and longitude.");

        if (string.IsNullOrWhiteSpace(model.Description))
        {
            model.Description = string.Join("\n\n", new[] { model.HistoricalBackground, model.ArchitectureSignificance }
                .Where(s => !string.IsNullOrWhiteSpace(s)));
            ModelState.Remove(nameof(model.Description));
        }

        if (imageFile is not null && imageFile.Length > 0)
        {
            try
            {
                model.MainImageUrl = await imageStorage.SaveAsync(imageFile, "sites");
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("", ex.Message);
            }
        }

        if (!ModelState.IsValid)
        {
            ViewBag.Categories = await db.Categories.Where(x => x.IsActive).OrderBy(x => x.Name).ToListAsync();
            ViewBag.AllSites = await db.HeritageSites.Where(x => !x.IsDeleted && x.Id != id).OrderBy(x => x.Name).ToListAsync();
            ViewBag.SelectedRelatedIds = (relatedSiteIds ?? []).ToHashSet();
            return View(model);
        }

        existing.Name = model.Name;
        existing.CategoryId = model.CategoryId;
        existing.ShortDescription = model.ShortDescription;
        existing.Description = model.Description;
        existing.HistoricalBackground = model.HistoricalBackground;
        existing.ArchitectureSignificance = model.ArchitectureSignificance;
        existing.Location = model.Location;
        existing.Address = model.Address;
        existing.GoogleMapsUrl = model.GoogleMapsUrl;
        existing.Latitude = model.Latitude;
        existing.Longitude = model.Longitude;
        existing.IsFeatured = model.IsFeatured;
        existing.IsPublished = model.IsPublished;
        if (!string.IsNullOrWhiteSpace(model.MainImageUrl))
            existing.MainImageUrl = model.MainImageUrl;

        await db.SaveChangesAsync();
        await SyncRelatedSitesAsync(existing.Id, relatedSiteIds ?? []);

        TempData["Success"] = $"Updated heritage site \"{existing.Name}\".";
        return RedirectToAction(nameof(Sites));
    }

    // Xoa mem di san (soft delete): giu nguyen du lieu lich su va binh luan
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteSite(int id)
    {
        var site = await db.HeritageSites.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
        if (site is null) return NotFound();
        site.IsDeleted = true;
        site.IsPublished = false;
        site.IsFeatured = false;
        await db.SaveChangesAsync();
        TempData["Success"] = $"Archived (soft-deleted) heritage site \"{site.Name}\".";
        return RedirectToAction(nameof(Sites));
    }

    // Dong bo danh sach di san lien quan (quan he 2 chieu, khong trung lap)
    private async Task SyncRelatedSitesAsync(int sourceId, int[] relatedSiteIds)
    {
        var validIds = relatedSiteIds.Where(rid => rid != sourceId).Distinct().ToList();
        var oldLinks = await db.HeritageSiteRelations
            .Where(x => x.SourceSiteId == sourceId)
            .ToListAsync();
        db.HeritageSiteRelations.RemoveRange(oldLinks);

        foreach (var rid in validIds)
        {
            db.HeritageSiteRelations.Add(new HeritageSiteRelation { SourceSiteId = sourceId, RelatedSiteId = rid });
            var reverseExists = await db.HeritageSiteRelations.AnyAsync(x => x.SourceSiteId == rid && x.RelatedSiteId == sourceId);
            if (!reverseExists)
                db.HeritageSiteRelations.Add(new HeritageSiteRelation { SourceSiteId = rid, RelatedSiteId = sourceId });
        }
        await db.SaveChangesAsync();
    }

    // Quan ly Other Heritage Locations (cac dia diem di san khac gan voi to chuc)
    [HttpGet]
    public async Task<IActionResult> OtherLocations() =>
        View(await db.OtherLocations.OrderByDescending(x => x.CreatedAt).ToListAsync());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateOtherLocation(OtherLocation model, IFormFile? imageFile)
    {
        if (imageFile is not null && imageFile.Length > 0)
        {
            try
            {
                model.ImageUrl = await imageStorage.SaveAsync(imageFile, "locations");
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(OtherLocations));
            }
        }

        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Please enter the location name.";
            return RedirectToAction(nameof(OtherLocations));
        }

        db.OtherLocations.Add(model);
        await db.SaveChangesAsync();
        TempData["Success"] = $"Added location \"{model.Name}\".";
        return RedirectToAction(nameof(OtherLocations));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleOtherLocation(int id)
    {
        var loc = await db.OtherLocations.FindAsync(id);
        if (loc is null) return NotFound();
        loc.IsActive = !loc.IsActive;
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(OtherLocations));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteOtherLocation(int id)
    {
        var loc = await db.OtherLocations.FindAsync(id);
        if (loc is null) return NotFound();
        db.OtherLocations.Remove(loc);
        await db.SaveChangesAsync();
        TempData["Success"] = "Location deleted successfully.";
        return RedirectToAction(nameof(OtherLocations));
    }

    public async Task<IActionResult> Events() => View(await db.Events.Include(x => x.Category).Include(x => x.Interests).OrderByDescending(x => x.StartAt).ToListAsync());

    // Quan ly Query: loc theo trang thai New / Replied
    public async Task<IActionResult> Queries(string? status)
    {
        var query = db.ContactQueries.AsQueryable();
        if (status == "New") query = query.Where(x => x.Status == QueryStatus.New);
        else if (status == "Replied") query = query.Where(x => x.Status == QueryStatus.Replied);
        ViewBag.Status = status;
        return View(await query.OrderByDescending(x => x.CreatedAt).ToListAsync());
    }

    // Admin nhap noi dung tra loi truc tiep cho Query (FR-09 / UC20)
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ReplyQuery(int id, string replyContent)
    {
        var query = await db.ContactQueries.FindAsync(id);
        if (query is null) return NotFound();
        if (string.IsNullOrWhiteSpace(replyContent))
        {
            TempData["Error"] = "Please enter a reply message.";
            return RedirectToAction(nameof(Queries));
        }

        query.ReplyContent = replyContent.Trim();
        query.RepliedBy = User.Identity?.Name ?? "Administrator";
        query.RepliedAt = DateTime.UtcNow;
        query.Status = QueryStatus.Replied;
        await db.SaveChangesAsync();

        // Gui email thong bao tu dong den nguoi dung khi Admin tra loi Query
        try
        {
            var subject = $"[HeritageTrail] Reply to your query: {query.Subject}";
            var body = $"<p>Hello <strong>{query.SenderName}</strong>,</p>"
                     + $"<p>A HeritageTrail administrator has replied to your query:</p>"
                     + $"<blockquote>{query.ReplyContent}</blockquote>"
                     + "<p>You can also sign in and review this response anytime under <strong>My Queries</strong>.</p>";
            await emailService.SendAsync(query.Email, subject, body);
        }
        catch { /* Khong lam gian doan luu phan hoi neu SMTP chua cau hinh */ }

        TempData["Success"] = $"Reply sent for query \"{query.Subject}\".";
        return RedirectToAction(nameof(Queries));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkReplied(int id)
    {
        var query = await db.ContactQueries.FindAsync(id);
        if (query is null) return NotFound();
        query.Status = QueryStatus.Replied;
        query.RepliedAt ??= DateTime.UtcNow;
        query.RepliedBy ??= User.Identity?.Name ?? "Administrator";
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Queries));
    }

    [HttpGet]
    public async Task<IActionResult> Categories() => View(await db.Categories.Include(x => x.Events).Include(x => x.HeritageSites).OrderBy(x => x.Name).ToListAsync());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateCategory(Category model)
    {
        if (!ModelState.IsValid) return RedirectToAction(nameof(Categories));
        db.Categories.Add(model);
        await db.SaveChangesAsync();
        db.CategoryActivityHistories.Add(new CategoryActivityHistory { CategoryId = model.Id, Action = "Create", Details = $"Created category {model.Name}" });
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Categories));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleCategory(int id)
    {
        var category = await db.Categories.FindAsync(id);
        if (category is null) return NotFound();
        category.IsActive = !category.IsActive;
        db.CategoryActivityHistories.Add(new CategoryActivityHistory { CategoryId = id, Action = category.IsActive ? "Activate" : "Deactivate", Details = $"Changed status for category {category.Name}" });
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Categories));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        var category = await db.Categories.Include(x => x.Events).Include(x => x.HeritageSites).FirstOrDefaultAsync(x => x.Id == id);
        if (category is null) return NotFound();
        if (category.Events.Count > 0 || category.HeritageSites.Count > 0)
        {
            TempData["Error"] = "Cannot delete a category that is currently used by heritage sites or events.";
            return RedirectToAction(nameof(Categories));
        }
        db.Categories.Remove(category);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Categories));
    }

    [HttpGet]
    public async Task<IActionResult> CategoryHistory(string? search)
    {
        var query = db.CategoryActivityHistories.Include(x => x.Category).AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(x => x.Action.Contains(search) || (x.Category != null && x.Category.Name.Contains(search)));
        ViewBag.Search = search;
        return View(await query.OrderByDescending(x => x.CreatedAt).Take(500).ToListAsync());
    }

    [HttpGet]
    public async Task<IActionResult> CategoryHistoryCsv(string? search)
    {
        var query = db.CategoryActivityHistories.Include(x => x.Category).AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(x => x.Action.Contains(search) || (x.Category != null && x.Category.Name.Contains(search)));
        var rows = await query.OrderByDescending(x => x.CreatedAt).ToListAsync();
        var csv = new System.Text.StringBuilder();
        csv.AppendLine("ThoiGian,Category,Action,Details");
        foreach (var row in rows)
            csv.AppendLine($"{row.CreatedAt:O},{EscapeCsv(row.Category?.Name)},{EscapeCsv(row.Action)},{EscapeCsv(row.Details)}");
        return File(System.Text.Encoding.UTF8.GetPreamble().Concat(System.Text.Encoding.UTF8.GetBytes(csv.ToString())).ToArray(), "text/csv", "category-history.csv");
    }

    // Xem danh sach thanh vien da dang ky va ho tro khoa / mo khoa tai khoan (FR-16)
    [HttpGet]
    public async Task<IActionResult> Members()
    {
        var users = await db.Users.OrderByDescending(x => x.CreatedAt).ToListAsync();
        return View(users);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleMemberLock(string id)
    {
        var currentUserId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (id == currentUserId)
        {
            TempData["Error"] = "You cannot lock your own currently signed-in administrator account.";
            return RedirectToAction(nameof(Members));
        }

        var user = await db.Users.FindAsync(id);
        if (user is null) return NotFound();

        var isLocked = user.LockoutEnd.HasValue && user.LockoutEnd > DateTimeOffset.UtcNow;
        if (isLocked)
        {
            user.LockoutEnd = null;
            TempData["Success"] = $"Unlocked account {user.Email}.";
        }
        else
        {
            user.LockoutEnabled = true;
            user.LockoutEnd = DateTimeOffset.UtcNow.AddYears(100);
            TempData["Success"] = $"Locked account {user.Email}.";
        }

        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Members));
    }

    [HttpGet]
    public async Task<IActionResult> CreateEvent()
    {
        ViewBag.Categories = await db.Categories.Where(x => x.IsActive).ToListAsync();
        return View(new Event { StartAt = DateTime.UtcNow.AddDays(1), Status = EventStatus.Draft });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateEvent(Event model)
    {
        var category = await db.Categories.FirstOrDefaultAsync(x => x.Id == model.CategoryId && x.IsActive);
        if (category is null) ModelState.AddModelError("", "Please select an active category.");
        if (!ModelState.IsValid)
        {
            ViewBag.Categories = await db.Categories.Where(x => x.IsActive).ToListAsync();
            return View(model);
        }
        db.Events.Add(model);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Events));
    }

    [HttpGet]
    public async Task<IActionResult> EditEvent(int id)
    {
        var item = await db.Events.FindAsync(id);
        if (item is null) return NotFound();
        ViewBag.Categories = await db.Categories.Where(x => x.IsActive).ToListAsync();
        return View(item);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EditEvent(int id, Event model)
    {
        if (id != model.Id) return BadRequest();
        if (!await db.Categories.AnyAsync(x => x.Id == model.CategoryId && x.IsActive))
            ModelState.AddModelError("", "Please select an active category.");
        if (!ModelState.IsValid)
        {
            ViewBag.Categories = await db.Categories.Where(x => x.IsActive).ToListAsync();
            return View(model);
        }
        db.Events.Update(model);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Events));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteEvent(int id)
    {
        var item = await db.Events.FindAsync(id);
        if (item is null) return NotFound();
        item.Status = EventStatus.Deleted;
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Events));
    }

    [HttpGet]
    public async Task<IActionResult> EventInterests(int id)
    {
        var item = await db.Events.Include(x => x.Category).Include(x => x.Interests).ThenInclude(x => x.User).FirstOrDefaultAsync(x => x.Id == id);
        if (item is null) return NotFound();
        return View(item);
    }

    [HttpGet]
    public async Task<IActionResult> EventInterestsCsv(int id)
    {
        var rows = await db.EventInterests.Include(x => x.User).Include(x => x.Event).Where(x => x.EventId == id).OrderByDescending(x => x.CreatedAt).ToListAsync();
        var csv = new System.Text.StringBuilder();
        csv.AppendLine("Email,FullName,CreatedAt");
        foreach (var row in rows)
            csv.AppendLine($"{EscapeCsv(row.User?.Email)},{EscapeCsv(row.User?.FullName)},{row.CreatedAt:O}");
        return File(System.Text.Encoding.UTF8.GetBytes(csv.ToString()), "text/csv", "event-interests.csv");
    }

    [HttpGet]
    public async Task<IActionResult> GalleryManage() => View(await db.GalleryImages.Include(x => x.HeritageSite).OrderByDescending(x => x.Id).ToListAsync());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateGalleryImage(GalleryImage model)
    {
        if (!ModelState.IsValid) return RedirectToAction(nameof(GalleryManage));
        db.GalleryImages.Add(model);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(GalleryManage));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteGalleryImage(int id)
    {
        var item = await db.GalleryImages.FindAsync(id);
        if (item is null) return NotFound();
        db.GalleryImages.Remove(item);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(GalleryManage));
    }

    [HttpGet]
    public async Task<IActionResult> About()
    {
        var content = await db.AboutContents.OrderBy(x => x.Id).FirstOrDefaultAsync();
        return View(content ?? new AboutContent());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> About(AboutContent model)
    {
        if (!ModelState.IsValid) return View(model);
        var existing = await db.AboutContents.OrderBy(x => x.Id).FirstOrDefaultAsync();
        if (existing is null) db.AboutContents.Add(model);
        else
        {
            existing.Title = model.Title;
            existing.Introduction = model.Introduction;
            existing.WhatWeDo = model.WhatWeDo;
            existing.Mission = model.Mission;
            existing.OurTeam = model.OurTeam;
            existing.OurAchievements = model.OurAchievements;
            existing.OurSupporters = model.OurSupporters;
            existing.ReadAboutUs = model.ReadAboutUs;
            existing.Vision = model.Vision;
            existing.Values = model.Values;
            existing.OriginStory = model.OriginStory;
            existing.ContactEmail = model.ContactEmail;
            existing.ContactPhone = model.ContactPhone;
            existing.ContactAddress = model.ContactAddress;
            existing.SocialLinks = model.SocialLinks;
        }
        await db.SaveChangesAsync();
        TempData["Success"] = "About & Contact content saved successfully.";
        return RedirectToAction(nameof(About));
    }

    private static string EscapeCsv(string? value)
    {
        if (string.IsNullOrEmpty(value)) return string.Empty;
        return '"' + value.Replace("\"", "\"\"") + '"';
    }
}
