using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OgrenciSistemi.Data;
using OgrenciSistemi.Models;

namespace OgrenciSistemi.Controllers
{
    [Authorize(Roles = "Ogrenci")]
    public class DuelloOgrenciController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public DuelloOgrenciController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        public async Task<IActionResult> Katil(int katilimId)
        {
            var ogrenci = await _userManager.GetUserAsync(User);

            var katilim = await _db.DuelloKatilimlar
                .Include(x => x.Duello)
                    .ThenInclude(d => d.Ders)
                .FirstOrDefaultAsync(x =>
                    x.Id == katilimId &&
                    x.OgrenciId == ogrenci.Id);

            if (katilim == null)
                return NotFound();

            // Tarih kontrolü
            var simdi = DateTime.Now;
            if (simdi < katilim.Duello.BaslangicTarihi || simdi > katilim.Duello.BitisTarihi)
                return Unauthorized();

            // İlk giriş
            if (!katilim.KatildiMi)
            {
                katilim.KatildiMi = true;
                katilim.GirisZamani = DateTime.Now;
                await _db.SaveChangesAsync();
            }

            return View(katilim);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Bitir(
    int katilimId,
    int toplamDakika,
    int dogru,
    int yanlis)
        {
            var katilim = await _db.DuelloKatilimlar.FindAsync(katilimId);

            if (katilim == null)
                return NotFound();

            katilim.ToplamSureDakika = toplamDakika;
            katilim.DogruSayisi = dogru;
            katilim.YanlisSayisi = yanlis;
            katilim.KatildiMi = true;
            katilim.CikisZamani = DateTime.Now;

            await _db.SaveChangesAsync();

            return RedirectToAction("Sonucum", new { katilimId });
        }

        [Authorize(Roles = "Ogrenci")]
        public async Task<IActionResult> Sonucum(int katilimId)
        {
            var ogrenciId = _userManager.GetUserId(User);

            var katilim = await _db.DuelloKatilimlar
                .AsNoTracking()
                .Include(x => x.Duello)
                    .ThenInclude(d => d.Ders)
                .FirstOrDefaultAsync(x =>
                    x.Id == katilimId &&
                    x.OgrenciId == ogrenciId &&
                    x.KatildiMi);

            if (katilim == null)
                return NotFound();

            //  Aynı düellodaki tüm katılımlar
            var tumKatilimlar = await _db.DuelloKatilimlar
                .Where(x => x.DuelloId == katilim.DuelloId && x.KatildiMi)
                .ToListAsync();

            //  Doğruya göre sıralama
            var dogruSirasi = tumKatilimlar
                .OrderByDescending(x => x.DogruSayisi)
                .ThenBy(x => x.ToplamSureDakika)
                .Select((x, index) => new { x.Id, Sira = index + 1 })
                .First(x => x.Id == katilim.Id)
                .Sira;

            //  Süreye göre sıralama
            var sureSirasi = tumKatilimlar
                .OrderBy(x => x.ToplamSureDakika)
                .ThenByDescending(x => x.DogruSayisi)
                .Select((x, index) => new { x.Id, Sira = index + 1 })
                .First(x => x.Id == katilim.Id)
                .Sira;

            ViewBag.DogruSirasi = dogruSirasi;
            ViewBag.SureSirasi = sureSirasi;
            ViewBag.ToplamKatilimci = tumKatilimlar.Count;

            return View(katilim);
        }


    }
}
