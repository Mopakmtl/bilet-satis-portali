using Microsoft.AspNetCore.Mvc;
using BiletSatis.Data;
using BiletSatis.Models;

namespace BiletSatis.Controllers
{
    public class SanatciController : Controller
    {
        private readonly AppDbContext _db;
        public SanatciController(AppDbContext db) { _db = db; }

        public IActionResult Index() => View(_db.Sanatcilar.ToList());

        public IActionResult Create() => View();

        [HttpPost]
        public IActionResult Create(Sanatci sanatci)
        {
            if (ModelState.IsValid) { _db.Sanatcilar.Add(sanatci); _db.SaveChanges(); return RedirectToAction("Index"); }
            return View(sanatci);
        }

        public IActionResult Edit(int id)
        {
            var s = _db.Sanatcilar.Find(id);
            return s == null ? NotFound() : View(s);
        }

        [HttpPost]
        public IActionResult Edit(Sanatci sanatci)
        {
            if (ModelState.IsValid) { _db.Sanatcilar.Update(sanatci); _db.SaveChanges(); return RedirectToAction("Index"); }
            return View(sanatci);
        }

        public IActionResult Delete(int id)
        {
            var s = _db.Sanatcilar.Find(id);
            return s == null ? NotFound() : View(s);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var s = _db.Sanatcilar.Find(id);
            if (s != null) { _db.Sanatcilar.Remove(s); _db.SaveChanges(); }
            return RedirectToAction("Index");
        }
    }
}
