using HeritageTrail.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HeritageTrail.Controllers;

public class GalleryController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index() =>
        View(await db.GalleryImages.Include(x => x.HeritageSite).OrderByDescending(x => x.Id).ToListAsync());
}
