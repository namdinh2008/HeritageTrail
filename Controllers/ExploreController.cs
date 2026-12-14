using HeritageTrail.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HeritageTrail.Controllers;

// Trang Explore: tim kiem theo tu khoa, danh muc, khu vuc va phan trang phia server
public class ExploreController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? search, int? categoryId, string? location, int page = 1)
    {
        const int pageSize = 8;
        if (page < 1) page = 1;

        var query = db.HeritageSites.Include(x => x.Category).Where(x => x.IsPublished && !x.IsDeleted);
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(x => x.Name.Contains(search) || x.ShortDescription.Contains(search) || x.Location.Contains(search));
        if (categoryId.HasValue)
            query = query.Where(x => x.CategoryId == categoryId);
        if (!string.IsNullOrWhiteSpace(location))
            query = query.Where(x => x.Location.Contains(location));

        var totalCount = await query.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)pageSize));
        if (page > totalPages) page = totalPages;

        var mapPoints = await query
            .Where(x => x.Latitude.HasValue && x.Longitude.HasValue)
            .Select(x => new
            {
                x.Id,
                x.Name,
                Category = x.Category!.Name,
                x.Location,
                x.ShortDescription,
                x.Latitude,
                x.Longitude
            })
            .ToListAsync();

        ViewBag.MapSitesJson = System.Text.Json.JsonSerializer.Serialize(mapPoints.Select(site => new
        {
            site.Id,
            site.Name,
            site.Category,
            site.Location,
            site.ShortDescription,
            site.Latitude,
            site.Longitude,
            Url = Url.Action("Details", "HeritageSites", new { id = site.Id })
        }), new System.Text.Json.JsonSerializerOptions { PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase });
        ViewBag.MapSiteCount = mapPoints.Count;

        var items = await query.OrderBy(x => x.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        ViewBag.Categories = await db.Categories.Where(x => x.IsActive).OrderBy(x => x.Name).ToListAsync();
        ViewBag.Search = search;
        ViewBag.CategoryId = categoryId;
        ViewBag.Location = location;
        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = totalPages;
        ViewBag.TotalCount = totalCount;
        return View(items);
    }
}
