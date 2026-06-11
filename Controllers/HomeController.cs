using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QRMenuSiparis.Data;

namespace QRMenuSiparis.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _db;

        public HomeController(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.Kategoriler = await _db.Kategoriler.OrderBy(k => k.Sira).ToListAsync();
            ViewBag.Urunler = await _db.Urunler.Include(u => u.Kategori).ToListAsync();
            return View();
        }
    }
}
