using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BiletSatis.Data;
using BiletSatis.Models;

namespace BiletSatis.Controllers
{
    public class KullaniciController : Controller
    {
        private readonly AppDbContext _db;
        public KullaniciController(AppDbContext db) { _db = db; }

        public IActionResult Register() => View();

        [HttpPost]
        public IActionResult Register(Kullanici kullanici)
        {
            if (_db.Kullanicilar.Any(k => k.Email == kullanici.Email))
                ModelState.AddModelError("Email", "Bu email kullaniliyor.");
            if (ModelState.IsValid)
            {
                _db.Kullanicilar.Add(kullanici);
                _db.SaveChanges();
                HttpContext.Session.SetInt32("KullaniciId", kullanici.Id);
                HttpContext.Session.SetString("KullaniciAd", kullanici.AdSoyad);
                return RedirectToAction("Index", "Home");
            }
            return View(kullanici);
        }

        public IActionResult Login() => View();

        [HttpPost]
        public IActionResult Login(string email, string sifre)
        {
            var k = _db.Kullanicilar.FirstOrDefault(x => x.Email == email && x.Sifre == sifre);
            if (k == null) { ViewBag.Error = "Hatali giris."; return View(); }
            HttpContext.Session.SetInt32("KullaniciId", k.Id);
            HttpContext.Session.SetString("KullaniciAd", k.AdSoyad);
            return RedirectToAction("Index", "Home");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
}
