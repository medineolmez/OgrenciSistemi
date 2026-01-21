using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OgrenciSistemi.Data;
using OgrenciSistemi.Models;

namespace OgrenciSistemi.Controllers
{
    [Authorize(Roles = "Admin,Ogretmen,Koc")]
    public class CalismaRaporController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CalismaRaporController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }


        //  ÇALIŞMA SÜRELERİ SIRALAMASI
        public async Task<IActionResult> Index(string tur = "gun")
        {
            var today = DateTime.Today;

            int fark = (int)today.DayOfWeek - (int)DayOfWeek.Monday;
            if (fark < 0) fark += 7;

            DateTime weekStart = today.AddDays(-fark);
            DateTime monthStart = new DateTime(today.Year, today.Month, 1);

            var ogrenciler = await _userManager.GetUsersInRoleAsync("Ogrenci");
            var ogrenciIds = ogrenciler.Select(o => o.Id).ToList();

            var sureler = await _context.CalismaSureleri
                .Where(s => ogrenciIds.Contains(s.KullaniciId))
                .ToListAsync();

            var liste = new List<OgrenciCalismaOzetViewModel>();

            foreach (var ogr in ogrenciler)
            {
                var ogrSureleri = sureler.Where(s => s.KullaniciId == ogr.Id);

                var model = new OgrenciCalismaOzetViewModel
                {
                    OgrenciId = ogr.Id,
                    Email = ogr.Email,
                    BugunDakika = ogrSureleri.Where(x => x.Baslangic.Date == today).Sum(x => x.Dakika),
                    BuHaftaDakika = ogrSureleri.Where(x => x.Baslangic.Date >= weekStart && x.Baslangic.Date <= today).Sum(x => x.Dakika),
                    BuAyDakika = ogrSureleri.Where(x => x.Baslangic.Date >= monthStart && x.Baslangic.Date <= today).Sum(x => x.Dakika),
                    ToplamDakika = ogrSureleri.Sum(x => x.Dakika)
                };

                liste.Add(model);
            }

            // Sıralama
            tur = tur?.ToLower() ?? "gun";

            liste = tur switch
            {
                "hafta" => liste.OrderByDescending(x => x.BuHaftaDakika).ToList(),
                "ay" => liste.OrderByDescending(x => x.BuAyDakika).ToList(),
                "toplam" => liste.OrderByDescending(x => x.ToplamDakika).ToList(),
                _ => liste.OrderByDescending(x => x.BugunDakika).ToList()
            };

            ViewBag.SiralamaTuru = tur;
            return View(liste);
        }


        //  TEST SIRALAMASI
        public async Task<IActionResult> TestSiralamasi(string tur = "yuzde")
        {
            var ogrenciler = await _userManager.GetUsersInRoleAsync("Ogrenci");
            var ogrenciIds = ogrenciler.Select(o => o.Id).ToList();

            var testKayitlari = await _context.OgrenciTestKayitlari
                .Include(x => x.Ders)
                .Where(t => ogrenciIds.Contains(t.UserId))
                .ToListAsync();

            var liste = new List<OgrenciTestOzetViewModel>();

            foreach (var ogr in ogrenciler)
            {
                var ogrTestler = testKayitlari.Where(t => t.UserId == ogr.Id);

                if (!ogrTestler.Any())
                    continue;

                int toplamSoru = ogrTestler.Sum(x => x.CozulenSoruSayisi);
                int toplamDogru = ogrTestler.Sum(x => x.DogruSayisi);
                int toplamYanlis = ogrTestler.Sum(x => x.YanlisSayisi);

                double basariYuzdesi = toplamSoru > 0
                    ? (double)toplamDogru * 100.0 / toplamSoru
                    : 0;

                var model = new OgrenciTestOzetViewModel
                {
                    OgrenciId = ogr.Id,
                    Email = ogr.Email,
                    CozulenTestSayisi = ogrTestler.Count(),
                    ToplamDogru = toplamDogru,
                    ToplamYanlis = toplamYanlis,
                    ToplamSoru = toplamSoru,
                    BasariYuzdesi = basariYuzdesi,

                    // Ders adları burada ekleniyor
                    Dersler = ogrTestler
                                .Select(x => x.Ders?.DersAdi ?? "Bilinmiyor")
                                .Distinct()
                                .ToList()
                };

                liste.Add(model);
            }

            // Sıralama türü
            tur = tur?.ToLower() ?? "yuzde";

            liste = tur switch
            {
                "test" => liste.OrderByDescending(x => x.CozulenTestSayisi).ToList(),
                "dogru" => liste.OrderByDescending(x => x.ToplamDogru).ToList(),
                _ => liste.OrderByDescending(x => x.BasariYuzdesi).ToList()
            };

            ViewBag.TestSiralamaTuru = tur;
            return View(liste);
        }
    }
}
