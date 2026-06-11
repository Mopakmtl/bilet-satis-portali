using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BiletSatis.Data;
using BiletSatis.Models;

namespace BiletSatis.Controllers
{
    public class BiletController : Controller
    {
        private readonly AppDbContext _db;
        public BiletController(AppDbContext db) { _db = db; }

        public IActionResult SatinAl(int id)
        {
            var userId = HttpContext.Session.GetInt32("KullaniciId");
            if (userId == null) return RedirectToAction("Login", "Kullanici");

            var etkinlik = _db.Etkinlikler.Include(e => e.Sanatci).FirstOrDefault(e => e.Id == id);
            if (etkinlik == null || etkinlik.KalanKoltuk <= 0) return RedirectToAction("Index", "Home");

            var kullanici = _db.Kullanicilar.Find(userId.Value);
            if (kullanici.Bakiye < etkinlik.Fiyat)
            {
                TempData["Error"] = "Yetersiz bakiye!";
                return RedirectToAction("Details", "Etkinlik", new { id });
            }

            kullanici.Bakiye -= etkinlik.Fiyat;
            etkinlik.KalanKoltuk--;

            var koltukNo = etkinlik.ToplamKoltuk - etkinlik.KalanKoltuk;
            var bilet = new Bilet
            {
                KullaniciId = userId.Value,
                EtkinlikId = id,
                KoltukNo = koltukNo,
                BenzersizBarkod = "TKT" + Guid.NewGuid().ToString().Substring(0, 8).ToUpper()
            };

            _db.Biletler.Add(bilet);
            _db.SaveChanges();

            TempData["Success"] = "Bilet basariyla satin alindi! Barkod: " + bilet.BenzersizBarkod;
            return RedirectToAction("MyTickets");
        }

        public IActionResult MyTickets()
        {
            var userId = HttpContext.Session.GetInt32("KullaniciId");
            if (userId == null) return RedirectToAction("Login", "Kullanici");

            var biletler = _db.Biletler
                .Include(b => b.Etkinlik).ThenInclude(e => e.Sanatci)
                .Where(b => b.KullaniciId == userId.Value)
                .OrderByDescending(b => b.AlisTarihi)
                .ToList();
            return View(biletler);
        }

        public IActionResult BiletDetay(int id)
        {
            var bilet = _db.Biletler
                .Include(b => b.Etkinlik).ThenInclude(e => e.Sanatci)
                .Include(b => b.Kullanici)
                .FirstOrDefault(b => b.Id == id);
            return bilet == null ? NotFound() : View(bilet);
        }
    }
}
