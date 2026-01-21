using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OgrenciSistemi.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using OgrenciSistemi.Models;

namespace OgrenciSistemi.Controllers
{
    [Authorize(Roles = "Ogretmen")]
    public class OgretmenController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public OgretmenController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var ogretmenId = _userManager.GetUserId(User);

            var ogrenciIds = await _context.OgretmenOgrenciler
                .Where(x => x.OgretmenId == ogretmenId)
                .Select(x => x.OgrenciId)
                .ToListAsync();

            var toplamOgrenci = ogrenciIds.Count;

            var bugun = DateTime.Today;

            var bugunTestSayisi = await _context.OgrenciTestKayitlari
                .Where(x =>
                    ogrenciIds.Contains(x.UserId) &&
                    x.Tarih.Date == bugun)
                .CountAsync();

            var aktifOgrenci = await _context.OgrenciTestKayitlari
                .Where(x =>
                    ogrenciIds.Contains(x.UserId) &&
                    x.Tarih.Date == bugun)
                .Select(x => x.UserId)
                .Distinct()
                .CountAsync();

            ViewBag.ToplamOgrenci = toplamOgrenci;
            ViewBag.BugunTest = bugunTestSayisi;
            ViewBag.AktifOgrenci = aktifOgrenci;

            return View();
        }

        public async Task<IActionResult> Ogrenciler()
        {
            var ogretmenId = _userManager.GetUserId(User);

            var ogrenciIds = await _context.OgretmenOgrenciler
                .Where(x => x.OgretmenId == ogretmenId)
                .Select(x => x.OgrenciId)
                .ToListAsync();

            var ogrenciler = await _userManager.Users
                .Where(u => ogrenciIds.Contains(u.Id))
                .ToListAsync();

            return View(ogrenciler);
        }

        // Öğrencilerin test kayıtları
        public IActionResult TestKayitlari()
        {
            var kayitlar = _context.OgrenciTestKayitlari
                .Include(x => x.Ders)
                .Include(x => x.User)
                .OrderByDescending(x => x.Tarih)
                .ToList();

            return View(kayitlar);
        }

    }
}

