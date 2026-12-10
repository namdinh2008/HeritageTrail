using HeritageTrail.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HeritageTrail.Controllers;

public class HomeController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        ViewBag.FeaturedSites = await db.HeritageSites.Include(x => x.Category)
            .Where(x => x.IsPublished && x.IsFeatured)
            .Take(4).ToListAsync();

        var now = DateTime.UtcNow;
        var featuredEvents = await db.Events
            .Where(x => x.Status == Models.EventStatus.Published && x.IsFeatured)
            .Where(x => (x.EndAt ?? x.StartAt) >= now)
            .OrderBy(x => x.StartAt).Take(3).ToListAsync();

        if (featuredEvents.Count == 0)
        {
            featuredEvents = await db.Events
                .Where(x => x.Status == Models.EventStatus.Published)
                .Where(x => (x.EndAt ?? x.StartAt) >= now)
                .OrderBy(x => x.StartAt).Take(3).ToListAsync();
        }
        ViewBag.FeaturedEvents = featuredEvents;

        return View();
    }

    public IActionResult Error() => View();
}
