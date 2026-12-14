using HeritageTrail.Data;
using HeritageTrail.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace HeritageTrail.Controllers;

// Quan ly trang About us (6 muc con) va trang Contact Us rieng (gui ContactQuery)
public class AboutController(ApplicationDbContext db) : Controller
{
    // Trang About us hien thi du 6 muc con theo de eProject
    public async Task<IActionResult> Index()
    {
        var content = await db.AboutContents.OrderBy(x => x.Id).FirstOrDefaultAsync();
        return View(content ?? new AboutContent());
    }

    // Trang Contact Us rieng de nguoi dung xem thong tin lien he va gui Query
    [HttpGet]
    public async Task<IActionResult> Contact()
    {
        ViewBag.About = await db.AboutContents.OrderBy(x => x.Id).FirstOrDefaultAsync() ?? new AboutContent();
        var model = new ContactQuery();
        if (User.Identity?.IsAuthenticated == true)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await db.Users.FirstOrDefaultAsync(x => x.Id == userId);
            if (user is not null)
            {
                model.SenderName = user.FullName;
                model.Email = user.Email ?? string.Empty;
            }
        }
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Contact(ContactQuery model)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.About = await db.AboutContents.OrderBy(x => x.Id).FirstOrDefaultAsync() ?? new AboutContent();
            return View(model);
        }

        // Tu dong gan UserId neu nguoi dung dang dang nhap de theo doi trong My Queries
        if (User.Identity?.IsAuthenticated == true)
        {
            model.UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        }

        db.ContactQueries.Add(model);
        await db.SaveChangesAsync();
        TempData["Success"] = "Thank you! Your query has been received and will be answered by an administrator shortly.";
        return RedirectToAction(nameof(Contact));
    }
}
