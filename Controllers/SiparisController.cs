using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QRMenuSiparis.Data;
using QRMenuSiparis.Models;
using System.Text.Json;

namespace QRMenuSiparis.Controllers
{
    public class SiparisController : Controller
    {
        private readonly AppDbContext _db;

        public SiparisController(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            var siparisler = await _db.Siparisler
                .Include(s => s.Masa)
                .Include(s => s.SiparisDetaylari!)
                    .ThenInclude(sd => sd.Urun)
                .OrderByDescending(s => s.Tarih)
                .ToListAsync();
            return View(siparisler);
        }

        [HttpPost]
        public async Task<IActionResult> SepeteEkle(int urunId, int adet = 1)
        {
            var urun = await _db.Urunler.FindAsync(urunId);
            if (urun == null) return NotFound();

            var sepet = HttpContext.Session.GetString("Sepet");
            var sepetList = string.IsNullOrEmpty(sepet)
                ? new List<SepetItem>()
                : JsonSerializer.Deserialize<List<SepetItem>>(sepet) ?? new();

            var mevcut = sepetList.FirstOrDefault(s => s.UrunId == urunId);
            if (mevcut != null)
            {
                mevcut.Adet += adet;
            }
            else
            {
                sepetList.Add(new SepetItem
                {
                    UrunId = urun.Id,
                    UrunAd = urun.Ad,
                    Fiyat = urun.Fiyat,
                    Adet = adet
                });
            }

            HttpContext.Session.SetString("Sepet", JsonSerializer.Serialize(sepetList));
            TempData["Success"] = $"{urun.Ad} sepete eklendi!";
            return RedirectToAction("Index", "Menu");
        }

        public async Task<IActionResult> SiparisVer()
        {
            var sepet = HttpContext.Session.GetString("Sepet");
            var sepetList = string.IsNullOrEmpty(sepet)
                ? new List<SepetItem>()
                : JsonSerializer.Deserialize<List<SepetItem>>(sepet) ?? new();

            if (!sepetList.Any())
            {
                TempData["Warning"] = "Sepetiniz boş.";
                return RedirectToAction("Index", "Menu");
            }

            ViewBag.Masalar = await _db.Masalar.ToListAsync();
            return View(sepetList);
        }

        [HttpPost]
        public async Task<IActionResult> SiparisVer(int? masaId)
        {
            var sepet = HttpContext.Session.GetString("Sepet");
            var sepetList = string.IsNullOrEmpty(sepet)
                ? new List<SepetItem>()
                : JsonSerializer.Deserialize<List<SepetItem>>(sepet) ?? new();

            if (!sepetList.Any())
            {
                TempData["Warning"] = "Sepetiniz boş.";
                return RedirectToAction("Index", "Menu");
            }

            var siparis = new Siparis
            {
                MasaId = masaId,
                Tarih = DateTime.Now,
                Durum = "Mutfakta",
                ToplamTutar = sepetList.Sum(s => s.Fiyat * s.Adet)
            };

            _db.Siparisler.Add(siparis);
            await _db.SaveChangesAsync();

            foreach (var item in sepetList)
            {
                _db.SiparisDetaylari.Add(new SiparisDetay
                {
                    SiparisId = siparis.Id,
                    UrunId = item.UrunId,
                    Adet = item.Adet,
                    AnlikFiyat = item.Fiyat
                });
            }
            await _db.SaveChangesAsync();

            HttpContext.Session.Remove("Sepet");
            TempData["Success"] = "Siparişiniz alındı!";
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public async Task<IActionResult> Odendi(int id)
        {
            var siparis = await _db.Siparisler.FindAsync(id);
            if (siparis == null) return NotFound();
            siparis.Durum = "Odendi";
            await _db.SaveChangesAsync();
            TempData["Success"] = "Ödeme alındı.";
            return RedirectToAction("Index");
        }

        public IActionResult SepetiTemizle()
        {
            HttpContext.Session.Remove("Sepet");
            return RedirectToAction("Index", "Menu");
        }

        [HttpPost]
        public IActionResult SepettenCikar(int urunId)
        {
            var sepet = HttpContext.Session.GetString("Sepet");
            var sepetList = string.IsNullOrEmpty(sepet)
                ? new List<SepetItem>()
                : JsonSerializer.Deserialize<List<SepetItem>>(sepet) ?? new();

            sepetList.RemoveAll(s => s.UrunId == urunId);
            HttpContext.Session.SetString("Sepet", JsonSerializer.Serialize(sepetList));
            return RedirectToAction("SiparisVer");
        }
    }

    public class SepetItem
    {
        public int UrunId { get; set; }
        public string UrunAd { get; set; }
        public decimal Fiyat { get; set; }
        public int Adet { get; set; }
    }
}
