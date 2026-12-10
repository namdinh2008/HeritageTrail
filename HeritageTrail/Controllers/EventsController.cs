using HeritageTrail.Data;
using HeritageTrail.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HeritageTrail.Controllers;

public class EventsController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? search)
    {
        var query = db.Events.Where(x => x.Status == EventStatus.Published);
        if (!string.IsNullOrWhiteSpace(search)) query = query.Where(x => x.Name.Contains(search));
        ViewBag.Search = search;
        return View(await query.OrderBy(x => x.StartAt).ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var item = await db.Events.Include(x => x.Interests).FirstOrDefaultAsync(x => x.Id == id && x.Status == EventStatus.Published);
        return item is null ? NotFound() : View(item);
    }

    [Authorize]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleInterest(int eventId)
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value;
        var existing = await db.EventInterests.FirstOrDefaultAsync(x => x.EventId == eventId && x.UserId == userId);
        if (existing is null) db.EventInterests.Add(new EventInterest { EventId = eventId, UserId = userId });
        else db.EventInterests.Remove(existing);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id = eventId });
    }
}
