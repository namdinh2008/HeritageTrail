using HeritageTrail.Data;
using HeritageTrail.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HeritageTrail.Controllers;

// Controller quan ly su kien / Our Programmes va chuc nang gui quan tam (I'm interested)
public class EventsController(ApplicationDbContext db) : Controller
{
    // Loc danh sach su kien theo tu khoa, danh muc va trang thai thoi gian (Upcoming/Ongoing/Past)
    public async Task<IActionResult> Index(string? search, int? categoryId, string? status)
    {
        var now = DateTime.UtcNow;
        var query = db.Events.Include(x => x.Category)
            .Where(x => x.Status == EventStatus.Published);

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(x => x.Name.Contains(search) || x.Description.Contains(search) || x.Location.Contains(search));
        if (categoryId.HasValue)
            query = query.Where(x => x.CategoryId == categoryId && x.Category != null && x.Category.IsActive);

        if (!string.IsNullOrWhiteSpace(status))
        {
            if (status == "Upcoming") query = query.Where(x => x.StartAt > now);
            else if (status == "Ongoing") query = query.Where(x => x.StartAt <= now && (x.EndAt ?? x.StartAt) >= now);
            else if (status == "Past") query = query.Where(x => (x.EndAt ?? x.StartAt) < now);
        }

        ViewBag.Search = search;
        ViewBag.CategoryId = categoryId;
        ViewBag.Status = status;
        ViewBag.Categories = await db.Categories.Where(x => x.IsActive).OrderBy(x => x.Name).ToListAsync();
        return View(await query.OrderBy(x => x.StartAt).Take(100).ToListAsync());
    }

    // Xem chi tiet mot su kien va so luot nguoi dung quan tam
    public async Task<IActionResult> Details(int id)
    {
        var item = await db.Events.Include(x => x.Category).Include(x => x.Interests).FirstOrDefaultAsync(x => x.Id == id && x.Status == EventStatus.Published);
        return item is null ? NotFound() : View(item);
    }

    // Bat/tat trang thai quan tam (I'm interested) - moi nguoi dung chi tinh 1 lan moi su kien
    [Authorize]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleInterest(int eventId)
    {
        var item = await db.Events.FindAsync(eventId);
        if (item is null) return NotFound();

        var now = DateTime.UtcNow;
        var hasEnded = (item.EndAt ?? item.StartAt) < now;
        if (item.Status != EventStatus.Published || hasEnded)
            return RedirectToAction(nameof(Details), new { id = eventId });

        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value;
        var existing = await db.EventInterests.FirstOrDefaultAsync(x => x.EventId == eventId && x.UserId == userId);
        if (existing is null) db.EventInterests.Add(new EventInterest { EventId = eventId, UserId = userId });
        else db.EventInterests.Remove(existing);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id = eventId });
    }
}
