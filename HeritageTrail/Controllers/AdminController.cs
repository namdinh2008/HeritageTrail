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

    public async Task<IActionResult> Events() => View(await db.Events.OrderByDescending(x => x.StartAt).ToListAsync());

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
}
