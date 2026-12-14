using HeritageTrail.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HeritageTrail.Controllers;

// Controller thu vien anh cong khai: hien thi danh sach hinh anh di san moi nhat
public class GalleryController(ApplicationDbContext db) : Controller
{
    // Tai danh sach anh kem ten di san lien ket
    public async Task<IActionResult> Index() =>
        View(await db.GalleryImages.Include(x => x.HeritageSite).OrderByDescending(x => x.Id).ToListAsync());
}
