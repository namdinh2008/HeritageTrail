using HeritageTrail.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HeritageTrail.Controllers;

// Controller trang chu: tong hop di san noi bat, su kien sap toi, danh muc va thu vien anh
public class HomeController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        // Lay toi da 6 di san noi bat da xuat ban va chua bi xoa mem
        ViewBag.FeaturedSites = await db.HeritageSites.Include(x => x.Category)
            .Where(x => x.IsPublished && x.IsFeatured && !x.IsDeleted)
            .OrderByDescending(x => x.CreatedAt)
            .Take(6).ToListAsync();

        // Lay toi da 3 su kien sap dien ra (uu tien su kien noi bat)
        var now = DateTime.UtcNow;
        var featuredEvents = await db.Events.Include(x => x.Category)
            .Where(x => x.Status == Models.EventStatus.Published && x.IsFeatured)
            .Where(x => (x.EndAt ?? x.StartAt) >= now)
            .OrderBy(x => x.StartAt).Take(3).ToListAsync();

        if (featuredEvents.Count == 0)
        {
            featuredEvents = await db.Events.Include(x => x.Category)
                .Where(x => x.Status == Models.EventStatus.Published)
                .Where(x => (x.EndAt ?? x.StartAt) >= now)
                .OrderBy(x => x.StartAt).Take(3).ToListAsync();
        }
        ViewBag.FeaturedEvents = featuredEvents;

        // Lay danh muc dang hoat dong, anh gallery moi nhat va so lieu tong quan
        ViewBag.Categories = await db.Categories
            .Where(x => x.IsActive)
            .OrderBy(x => x.Name)
            .ToListAsync();

        ViewBag.GalleryImages = await db.GalleryImages.Include(x => x.HeritageSite)
            .OrderByDescending(x => x.Id)
            .Take(4).ToListAsync();

        ViewBag.TotalSites = await db.HeritageSites.CountAsync(x => x.IsPublished && !x.IsDeleted);
        ViewBag.TotalEvents = await db.Events.CountAsync(x => x.Status == Models.EventStatus.Published && (x.EndAt ?? x.StartAt) >= now);

        return View();
    }

    public IActionResult Error() => View();
}
