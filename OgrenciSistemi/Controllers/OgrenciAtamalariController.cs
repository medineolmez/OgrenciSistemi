using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OgrenciSistemi.Data;
using OgrenciSistemi.Models;

namespace OgrenciSistemi.Controllers
{
    [Authorize(Roles = "Admin")]
    public class OgrenciAtamalariController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public OgrenciAtamalariController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // --------------------- LİSTE ---------------------
        public async Task<IActionResult> Index()
        {
            var ogrenciler = await _userManager.GetUsersInRoleAsync("Ogrenci");

            var liste = new List<OgrenciAtamaViewModel>();

            foreach (var ogr in ogrenciler)
            {
                // Öğretmen
                var ogretmenId = await _context.OgretmenOgrenciler
                    .Where(x => x.OgrenciId == ogr.Id)
                    .Select(x => x.OgretmenId)
                    .FirstOrDefaultAsync();

                string ogretmenEmail = "-";

                if (!string.IsNullOrEmpty(ogretmenId))
                {
                    var ogretmen = await _userManager.FindByIdAsync(ogretmenId);
                    ogretmenEmail = ogretmen?.Email ?? "-";
                }

                // Koç
                var kocId = await _context.KocOgrenciler
                    .Where(x => x.OgrenciId == ogr.Id)
                    .Select(x => x.KocId)
                    .FirstOrDefaultAsync();

                string kocEmail = "-";

                if (!string.IsNullOrEmpty(kocId))
                {
                    var koc = await _userManager.FindByIdAsync(kocId);
                    kocEmail = koc?.Email ?? "-";
                }

                liste.Add(new OgrenciAtamaViewModel
                {
                    OgrenciId = ogr.Id,
                    OgrenciEmail = ogr.Email,
                    OgretmenEmail = ogretmenEmail,
                    KocEmail = kocEmail
                });
            }

            return View(liste);
        }

        // --------------------- DÜZENLE (GET) ---------------------
        public async Task<IActionResult> Edit(string id)   // id = OgrenciId
        {
            var ogrenci = await _userManager.FindByIdAsync(id);
            if (ogrenci == null) return NotFound();

            // Tüm öğretmenler & koçlar
            var ogretmenler = await _userManager.GetUsersInRoleAsync("Ogretmen");
            var koclar = await _userManager.GetUsersInRoleAsync("Koc");

            // Mevcut atamalar
            var ogretmenId = await _context.OgretmenOgrenciler
                .Where(x => x.OgrenciId == id)
                .Select(x => x.OgretmenId)
                .FirstOrDefaultAsync();

            var kocId = await _context.KocOgrenciler
                .Where(x => x.OgrenciId == id)
                .Select(x => x.KocId)
                .FirstOrDefaultAsync();

            ViewBag.Ogretmenler = ogretmenler;
            ViewBag.Koclar = koclar;

            var model = new OgrenciAtamaViewModel
            {
                OgrenciId = id,
                OgrenciEmail = ogrenci.Email,
                SeciliOgretmenId = ogretmenId,
                SeciliKocId = kocId
            };

            return View(model);
        }

        // --------------------- DÜZENLE (POST) ---------------------
        [HttpPost]
        public async Task<IActionResult> Edit(OgrenciAtamaViewModel model)
        {
            var ogrenciId = model.OgrenciId;

            // ----- ÖĞRETMEN -----
            var ogKayit = await _context.OgretmenOgrenciler
                .FirstOrDefaultAsync(x => x.OgrenciId == ogrenciId);

            if (string.IsNullOrEmpty(model.SeciliOgretmenId))
            {
                // Seçili öğretmen yoksa, kayıt varsa sil
                if (ogKayit != null)
                    _context.OgretmenOgrenciler.Remove(ogKayit);
            }
            else
            {
                if (ogKayit == null)
                {
                    _context.OgretmenOgrenciler.Add(new OgretmenOgrenci
                    {
                        OgrenciId = ogrenciId,
                        OgretmenId = model.SeciliOgretmenId
                    });
                }
                else
                {
                    ogKayit.OgretmenId = model.SeciliOgretmenId;
                }
            }

            // ----- KOÇ -----
            var kocKayit = await _context.KocOgrenciler
                .FirstOrDefaultAsync(x => x.OgrenciId == ogrenciId);

            if (string.IsNullOrEmpty(model.SeciliKocId))
            {
                if (kocKayit != null)
                    _context.KocOgrenciler.Remove(kocKayit);
            }
            else
            {
                if (kocKayit == null)
                {
                    _context.KocOgrenciler.Add(new KocOgrenci
                    {
                        OgrenciId = ogrenciId,
                        KocId = model.SeciliKocId
                    });
                }
                else
                {
                    kocKayit.KocId = model.SeciliKocId;
                }
            }

            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }
    }
}

