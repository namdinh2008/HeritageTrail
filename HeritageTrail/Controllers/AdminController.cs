using HeritageTrail.Data;
using HeritageTrail.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HeritageTrail.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        ViewBag.SiteCount = await db.HeritageSites.CountAsync();
        ViewBag.EventCount = await db.Events.CountAsync();
        ViewBag.NewQueryCount = await db.ContactQueries.CountAsync(x => x.Status == QueryStatus.New);
        ViewBag.UserCount = await db.Users.CountAsync();
        ViewBag.RecentSites = await db.HeritageSites.OrderByDescending(x => x.CreatedAt).Take(5).ToListAsync();
        return View();
    }

    public async Task<IActionResult> Sites() =>
        View(await db.HeritageSites.Include(x => x.Category).OrderBy(x => x.Name).ToListAsync());

    [HttpGet]
    public async Task<IActionResult> CreateSite()
    {
        ViewBag.Categories = await db.Categories.ToListAsync();
        return View(new HeritageSite());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateSite(HeritageSite model)
    {
        ViewBag.Categories = await db.Categories.ToListAsync();
        if (!ModelState.IsValid) return View(model);
        db.HeritageSites.Add(model);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Sites));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteSite(int id)
    {
        var site = await db.HeritageSites.FindAsync(id);
        if (site is null) return NotFound();
        db.HeritageSites.Remove(site);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Sites));
    }

    public async Task<IActionResult> Events() => View(await db.Events.Include(x => x.Category).Include(x => x.Interests).OrderByDescending(x => x.StartAt).ToListAsync());

    public async Task<IActionResult> Queries() => View(await db.ContactQueries.OrderByDescending(x => x.CreatedAt).ToListAsync());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkReplied(int id)
    {
        var query = await db.ContactQueries.FindAsync(id);
        if (query is null) return NotFound();
        query.Status = QueryStatus.Replied;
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
        db.CategoryActivityHistories.Add(new CategoryActivityHistory { CategoryId = model.Id, Action = "Create", Details = $"Tạo danh mục {model.Name}" });
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Categories));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleCategory(int id)
    {
        var category = await db.Categories.FindAsync(id);
        if (category is null) return NotFound();
        category.IsActive = !category.IsActive;
        db.CategoryActivityHistories.Add(new CategoryActivityHistory { CategoryId = id, Action = category.IsActive ? "Activate" : "Deactivate", Details = $"Đổi trạng thái danh mục {category.Name}" });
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
            TempData["Error"] = "Không thể xóa danh mục đang được di sản hoặc sự kiện sử dụng.";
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

    [HttpGet]
    public async Task<IActionResult> Members()
    {
        var users = await db.Users.OrderBy(x => x.UserName).ToListAsync();
        return View(users);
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
        if (category is null) ModelState.AddModelError("", "Vui lòng chọn danh mục đang hoạt động.");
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
            ModelState.AddModelError("", "Vui lòng chọn danh mục đang hoạt động.");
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
        var content = await db.AboutContents.FirstOrDefaultAsync();
        return View(content ?? new AboutContent());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> About(AboutContent model)
    {
        if (!ModelState.IsValid) return View(model);
        var existing = await db.AboutContents.FirstOrDefaultAsync();
        if (existing is null) db.AboutContents.Add(model);
        else
        {
            existing.Title = model.Title;
            existing.Introduction = model.Introduction;
            existing.Mission = model.Mission;
            existing.Vision = model.Vision;
            existing.Values = model.Values;
            existing.OriginStory = model.OriginStory;
            existing.ContactEmail = model.ContactEmail;
            existing.ContactPhone = model.ContactPhone;
            existing.SocialLinks = model.SocialLinks;
        }
        await db.SaveChangesAsync();
        TempData["Success"] = "Đã lưu nội dung giới thiệu.";
        return RedirectToAction(nameof(About));
    }

    private static string EscapeCsv(string? value)
    {
        if (string.IsNullOrEmpty(value)) return string.Empty;
        return '"' + value.Replace("\"", "\"\"") + '"';
    }
}
