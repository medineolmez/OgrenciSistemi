using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OgrenciSistemi.Data;
using OgrenciSistemi.Models;

namespace OgrenciSistemi.Controllers
{
    [Authorize(Roles = "Koc")]
    public class KocDuelloController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public KocDuelloController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        //  KOÇ – BİTEN DÜELLOLAR
        public async Task<IActionResult> BitenDuellolarim()
        {
            var kocId = _userManager.GetUserId(User);

            var duellolar = await _db.Duellolar
                .Include(d => d.Ders)
                .Where(d =>
                    d.KocId == kocId &&
                    d.BitisTarihi < DateTime.Now)
                .OrderByDescending(d => d.BitisTarihi)
                .ToListAsync();

            return View(duellolar);
        }

        //  KOÇ – DÜELLO SONUÇLARI (ADMİN MANTIĞI)
        public async Task<IActionResult> Sonuclar(int duelloId, string siralama)
        {
            var kocId = _userManager.GetUserId(User);

            // Güvenlik: Bu düello bu koça mı ait?
            var duello = await _db.Duellolar
                .FirstOrDefaultAsync(d => d.Id == duelloId && d.KocId == kocId);

            if (duello == null)
                return Unauthorized();

            var query = _db.DuelloKatilimlar
                .Include(x => x.Ogrenci)
                .Where(x => x.DuelloId == duelloId);

            query = siralama switch
            {
                "dogru" => query
                    .OrderByDescending(x => x.DogruSayisi)
                    .ThenBy(x => x.ToplamSureDakika),

                "sure" => query
                    .OrderByDescending(x => x.ToplamSureDakika)
                    .ThenBy(x => x.DogruSayisi),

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

