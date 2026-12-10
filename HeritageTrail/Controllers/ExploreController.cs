using HeritageTrail.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HeritageTrail.Controllers;

public class ExploreController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? search, int? categoryId)
    {
        var query = db.HeritageSites.Include(x => x.Category).Where(x => x.IsPublished);
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(x => x.Name.Contains(search) || x.Location.Contains(search));
        if (categoryId.HasValue) query = query.Where(x => x.CategoryId == categoryId);
        ViewBag.Categories = await db.Categories.ToListAsync();
        ViewBag.Search = search;
        ViewBag.CategoryId = categoryId;
        return View(await query.ToListAsync());
    }
}
