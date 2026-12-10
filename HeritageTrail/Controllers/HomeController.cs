using HeritageTrail.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HeritageTrail.Controllers;

public class HomeController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        ViewBag.FeaturedSites = await db.HeritageSites.Include(x => x.Category)
            .Where(x => x.IsPublished && x.IsFeatured).Take(3).ToListAsync();
        ViewBag.FeaturedEvents = await db.Events.Where(x => x.Status == Models.EventStatus.Published)
            .OrderBy(x => x.StartAt).Take(2).ToListAsync();
        return View();
    }

    public IActionResult Error() => View();
}
