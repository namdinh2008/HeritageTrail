using HeritageTrail.Data;
using HeritageTrail.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HeritageTrail.Controllers;

public class HeritageSitesController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? search, int? categoryId)
    {
        var query = db.HeritageSites.Include(x => x.Category).Where(x => x.IsPublished);
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(x => x.Name.Contains(search) || x.ShortDescription.Contains(search));
        if (categoryId.HasValue) query = query.Where(x => x.CategoryId == categoryId);
        ViewBag.Categories = await db.Categories.OrderBy(x => x.Name).ToListAsync();
        ViewBag.Search = search;
        ViewBag.CategoryId = categoryId;
        return View(await query.OrderBy(x => x.Name).ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var site = await db.HeritageSites.Include(x => x.Category)
            .Include(x => x.Images).Include(x => x.Comments).ThenInclude(x => x.User)
            .FirstOrDefaultAsync(x => x.Id == id && x.IsPublished);
        return site is null ? NotFound() : View(site);
    }

    [Authorize]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddComment(int heritageSiteId, string content)
    {
        if (string.IsNullOrWhiteSpace(content) || content.Length > 1000)
            return RedirectToAction(nameof(Details), new { id = heritageSiteId });

        db.Comments.Add(new Comment
        {
            HeritageSiteId = heritageSiteId,
            Content = content.Trim(),
            UserId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value
        });
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id = heritageSiteId });
    }

    [Authorize]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteComment(int id)
    {
        var comment = await db.Comments.FindAsync(id);
        if (comment is null) return NotFound();
        var isAdmin = User.IsInRole("Admin");
        if (!isAdmin && comment.UserId != User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value)
            return Forbid();
        var siteId = comment.HeritageSiteId;
        db.Comments.Remove(comment);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id = siteId });
    }
}
