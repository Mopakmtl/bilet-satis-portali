using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BiletSatis.Data;
using BiletSatis.Models;

namespace BiletSatis.Controllers
{
    public class EtkinlikController : Controller
    {
        private readonly AppDbContext _db;
        public EtkinlikController(AppDbContext db) { _db = db; }

        public IActionResult Index()
        {
            var etkinlikler = _db.Etkinlikler.Include(e => e.Sanatci).OrderBy(e => e.Tarih).ToList();
            return View(etkinlikler);
        }

        public IActionResult Create()
        {
            ViewBag.Sanatcilar = _db.Sanatcilar.ToList();
            return View();
        }

        [HttpPost]
        public IActionResult Create(Etkinlik etkinlik)
        {
            if (ModelState.IsValid)
            {
                etkinlik.KalanKoltuk = etkinlik.ToplamKoltuk;
                _db.Etkinlikler.Add(etkinlik);
                _db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.Sanatcilar = _db.Sanatcilar.ToList();
            return View(etkinlik);
        }

        public IActionResult Edit(int id)
        {
            var e = _db.Etkinlikler.Find(id);
            if (e == null) return NotFound();
            ViewBag.Sanatcilar = _db.Sanatcilar.ToList();
            return View(e);
        }

        [HttpPost]
        public IActionResult Edit(Etkinlik etkinlik)
        {
            if (ModelState.IsValid) { _db.Etkinlikler.Update(etkinlik); _db.SaveChanges(); return RedirectToAction("Index"); }
            ViewBag.Sanatcilar = _db.Sanatcilar.ToList();
            return View(etkinlik);
        }

        public IActionResult Delete(int id)
        {
            var e = _db.Etkinlikler.Include(x => x.Sanatci).FirstOrDefault(x => x.Id == id);
            return e == null ? NotFound() : View(e);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var e = _db.Etkinlikler.Find(id);
            if (e != null) { _db.Etkinlikler.Remove(e); _db.SaveChanges(); }
            return RedirectToAction("Index");
        }

        public IActionResult Details(int id)
        {
            var e = _db.Etkinlikler.Include(x => x.Sanatci).FirstOrDefault(x => x.Id == id);
            return e == null ? NotFound() : View(e);
        }
    }
}
