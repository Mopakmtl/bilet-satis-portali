using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BiletSatis.Data;

namespace BiletSatis.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _db;
        public HomeController(AppDbContext db) { _db = db; }

        public IActionResult Index()
        {
            var etkinlikler = _db.Etkinlikler
                .Include(e => e.Sanatci)
                .Where(e => e.Tarih >= DateTime.Now)
                .OrderBy(e => e.Tarih)
                .ToList();
            return View(etkinlikler);
        }
    }
}
