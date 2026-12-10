using HeritageTrail.Data;
using HeritageTrail.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HeritageTrail.Controllers;

public class AboutController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var content = await db.AboutContents.FirstOrDefaultAsync();
        return View(content);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Contact(ContactQuery model)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Vui lòng nhập đầy đủ và đúng định dạng thông tin liên hệ.";
            return RedirectToAction(nameof(Index));
        }
        db.ContactQueries.Add(model);
        await db.SaveChangesAsync();
        TempData["Success"] = "Cảm ơn bạn! Nội dung liên hệ đã được ghi nhận.";
        return RedirectToAction(nameof(Index));
    }
}
