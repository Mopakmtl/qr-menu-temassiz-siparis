using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QRMenuSiparis.Data;

namespace QRMenuSiparis.Controllers
{
    public class MenuController : Controller
    {
        private readonly AppDbContext _db;

        public MenuController(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index(int? kategoriId)
        {
            ViewBag.Kategoriler = await _db.Kategoriler.OrderBy(k => k.Sira).ToListAsync();

            var urunler = _db.Urunler.Include(u => u.Kategori).AsQueryable();
            if (kategoriId.HasValue)
                urunler = urunler.Where(u => u.KategoriId == kategoriId.Value);

            ViewBag.SecilenKategori = kategoriId;
            return View(await urunler.ToListAsync());
        }
    }
}
