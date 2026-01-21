using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OgrenciSistemi.Data;

namespace OgrenciSistemi.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminDuelloController : Controller
    {
        private readonly ApplicationDbContext _db;

        public AdminDuelloController(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            var duellolar = await _db.Duellolar
                .Include(d => d.Ders)
                .Include(d => d.Koc)
                .OrderByDescending(d => d.OlusturmaTarihi)
                .ToListAsync();

            return View(duellolar);
        }

        public async Task<IActionResult> Sonuclar(int duelloId, string siralama)
        {
            var query = _db.DuelloKatilimlar
                .Include(x => x.Ogrenci)
                .Where(x => x.DuelloId == duelloId);

            query = siralama switch
            {
                "dogru" => query
                    .OrderByDescending(x => x.DogruSayisi)
                    .ThenBy(x => x.ToplamSureDakika),

                "sure" => query
                    .OrderByDescending(x => x.ToplamSureDakika),

                _ => query
                    .OrderByDescending(x => x.DogruSayisi)
                    .ThenBy(x => x.ToplamSureDakika)
            };

            var sonuc = await query.ToListAsync();

            ViewBag.DuelloId = duelloId;
            ViewBag.Siralama = siralama;

            return View(sonuc);
        }

    }
}
