using HeritageTrail.Data;
using HeritageTrail.Models;
using Microsoft.AspNetCore.Mvc;

namespace HeritageTrail.Controllers;

public class AboutController(ApplicationDbContext db) : Controller
{
    public IActionResult Index() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Contact(ContactQuery model)
    {
        if (!ModelState.IsValid) return View("Index", model);
        db.ContactQueries.Add(model);
        await db.SaveChangesAsync();
        TempData["Success"] = "Cảm ơn bạn! Nội dung liên hệ đã được ghi nhận.";
        return RedirectToAction(nameof(Index));
    }
}
