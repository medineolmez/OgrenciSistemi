using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OgrenciSistemi.Data;
using OgrenciSistemi.Models;

namespace OgrenciSistemi.Controllers
{
    [Authorize(Roles = "Koc")]
    public class DuelloController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public DuelloController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        // -------------------- OLUŞTUR (GET) --------------------
        public async Task<IActionResult> Olustur()
        {
            ViewBag.Dersler = await _db.Dersler.ToListAsync();
            return View();
        }

        // -------------------- OLUŞTUR (POST) --------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Olustur(int dersId, DateTime baslangic, DateTime bitis)
        {
            if (bitis <= baslangic)
            {
                ModelState.AddModelError("", "Bitiş tarihi başlangıçtan sonra olmalıdır.");
                ViewBag.Dersler = await _db.Dersler.ToListAsync();
                return View();
            }

            var koc = await _userManager.GetUserAsync(User);

            var duello = new Duello
            {
                KocId = koc.Id,
                DersId = dersId,
                BaslangicTarihi = baslangic,
                BitisTarihi = bitis,
                OlusturmaTarihi = DateTime.Now,
                AktifMi = true
            };

            _db.Duellolar.Add(duello);
            await _db.SaveChangesAsync();

            // Koçun öğrencilerine katılım kaydı aç
            var ogrenciIdleri = await _db.KocOgrenciler
                .Where(x => x.KocId == koc.Id)
                .Select(x => x.OgrenciId)
                .ToListAsync();

            foreach (var ogrenciId in ogrenciIdleri)
            {
                _db.DuelloKatilimlar.Add(new DuelloKatilim
                {
                    DuelloId = duello.Id,
                    OgrenciId = ogrenciId,
                    KatildiMi = false
                });
            }

            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Liste));
        }

        // -------------------- LİSTE --------------------
        public async Task<IActionResult> Liste()
        {
            var kocId = _userManager.GetUserId(User);

            var duellolar = await _db.Duellolar
                .Include(d => d.Ders)
                .Where(d => d.KocId == kocId)
                .OrderByDescending(d => d.OlusturmaTarihi)
                .ToListAsync();

            return View(duellolar);
        }


        // -------------------- DÜZENLE (POST) --------------------
        
        [HttpGet]
        [Authorize(Roles = "Koc")]
        public async Task<IActionResult> Duzenle(int id)
        {
            var koc = await _userManager.GetUserAsync(User);

            var duello = await _db.Duellolar
                .FirstOrDefaultAsync(x => x.Id == id && x.KocId == koc.Id);

            if (duello == null)
                return NotFound();

            if (DateTime.Now >= duello.BaslangicTarihi)
            {
                TempData["Hata"] = "Başlamış düello düzenlenemez.";
                return RedirectToAction("Liste");
            }

            ViewBag.Dersler = await _db.Dersler.ToListAsync();
            return View(duello);
        }
       
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Koc")]
        public async Task<IActionResult> Duzenle(Duello model)
        {
            var duello = await _db.Duellolar.FindAsync(model.Id);

            if (duello == null)
                return NotFound();

            if (DateTime.Now >= duello.BaslangicTarihi)
            {
                TempData["Hata"] = "Başlamış düello düzenlenemez.";
                return RedirectToAction("Liste");
            }

            duello.DersId = model.DersId;
            duello.BaslangicTarihi = model.BaslangicTarihi;
            duello.BitisTarihi = model.BitisTarihi;

            await _db.SaveChangesAsync();
            return RedirectToAction("Liste");
        }



        // -------------------- SİL --------------------
        [Authorize(Roles = "Koc")]
        public async Task<IActionResult> Sil(int id)
        {
            var koc = await _userManager.GetUserAsync(User);

            var duello = await _db.Duellolar
                .FirstOrDefaultAsync(x => x.Id == id && x.KocId == koc.Id);

            if (duello == null)
                return NotFound();

            if (DateTime.Now >= duello.BaslangicTarihi)
            {
                TempData["Hata"] = "Başlamış düello silinemez.";
                return RedirectToAction("Liste");
            }

            _db.Duellolar.Remove(duello);
            await _db.SaveChangesAsync();

            return RedirectToAction("Liste");
        }

    }
}
