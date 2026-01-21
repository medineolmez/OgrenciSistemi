using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OgrenciSistemi.Data;
using OgrenciSistemi.Models;
using OgrenciSistemi.Services;
using System.Text;

namespace OgrenciSistemi.Controllers
{
    [Authorize(Roles = "Ogrenci")]
    public class OgrenciController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly OllamaService _ollamaService;

        public OgrenciController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            OllamaService ollamaService)
        {
            _context = context;
            _userManager = userManager;
            _ollamaService = ollamaService;
        }
        //                    DASHBOARD (INDEX)
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            DateTime today = DateTime.Today;

            //  ÇALIŞMA SÜRELERİ 
            var sureler = await _context.CalismaSureleri
                .Where(x => x.KullaniciId == userId)
                .ToListAsync();

            int bugun = sureler
                .Where(x => x.Baslangic.Date == today)
                .Sum(x => x.Dakika);

            DateTime weekStart = today.AddDays(-(int)today.DayOfWeek + (int)DayOfWeek.Monday);

            int hafta = sureler
                .Where(x => x.Baslangic.Date >= weekStart)
                .Sum(x => x.Dakika);

            DateTime monthStart = new DateTime(today.Year, today.Month, 1);

            int ay = sureler
                .Where(x => x.Baslangic.Date >= monthStart)
                .Sum(x => x.Dakika);

            //  SON 7 GÜN KAÇ GÜN ÇALIŞILDI 
            int son7GunCalisma = sureler
                .Where(x => x.Baslangic.Date >= today.AddDays(-6))
                .Select(x => x.Baslangic.Date)
                .Distinct()
                .Count();

            //  TESTLER 
            var testler = await _context.OgrenciTestKayitlari
                .Where(x => x.UserId == userId)
                .Include(x => x.Ders)
                .ToListAsync();

            int toplamDogru = testler.Sum(x => x.DogruSayisi);
            int toplamSoru = testler.Sum(x => x.CozulenSoruSayisi);

            double basariYuzdesi = toplamSoru > 0
                ? Math.Round((double)toplamDogru * 100 / toplamSoru, 1)
                : 0;

            //  BAŞARI MESAJI 
            string basariMesaj;
            if (basariYuzdesi >= 80)
                basariMesaj = "Harika gidiyorsun 🔥";
            else if (basariYuzdesi >= 60)
                basariMesaj = "İyi durumdasın 👍";
            else
                basariMesaj = "Biraz daha çalışmalısın 💪";

            //  EN ÇOK ÇALIŞILAN DERS 
            string enCokDers = "Henüz veri yok";

            var dersGrup = testler
                .GroupBy(x => x.Ders?.DersAdi)
                .Select(g => new
                {
                    Ders = g.Key,
                    Soru = g.Sum(x => x.CozulenSoruSayisi)
                })
                .OrderByDescending(x => x.Soru)
                .FirstOrDefault();

            if (dersGrup != null && !string.IsNullOrEmpty(dersGrup.Ders))
                enCokDers = dersGrup.Ders;

            //  HAFTALIK GRAFİK 
            string[] haftalikGunler = { "Pzt", "Sal", "Çar", "Per", "Cum", "Cts", "Paz" };
            int[] haftalikDakikalar = new int[7];

            for (int i = 0; i < 7; i++)
            {
                DateTime gun = weekStart.AddDays(i).Date;
                haftalikDakikalar[i] = sureler
                    .Where(x => x.Baslangic.Date == gun)
                    .Sum(x => x.Dakika);
            }

            //  AYLIK GRAFİK (4 HAFTA) 
            var aylikGunler = new List<string>();
            var aylikDakikalar = new List<int>();

            for (int i = 0; i < 4; i++)
            {
                DateTime start = monthStart.AddDays(i * 7);
                DateTime end = start.AddDays(7);

                aylikGunler.Add($"{i + 1}. Hafta");

                aylikDakikalar.Add(
                    sureler.Where(x => x.Baslangic >= start && x.Baslangic < end)
                           .Sum(x => x.Dakika)
                );
            }

            //  VIEWBAG 
            ViewBag.Bugun = bugun;
            ViewBag.Hafta = hafta;
            ViewBag.Ay = ay;
            ViewBag.Basari = basariYuzdesi;
            ViewBag.BasariMesaj = basariMesaj;
            ViewBag.Son7GunCalisma = son7GunCalisma;
            ViewBag.EnCokDers = enCokDers;

            ViewBag.HaftalikGunler = haftalikGunler;
            ViewBag.HaftalikDakikalar = haftalikDakikalar;
            ViewBag.AylikGunler = aylikGunler;
            ViewBag.AylikDakikalar = aylikDakikalar;

            return View();
        }

        //                    ANALİZ
        public async Task<IActionResult> Analiz()
        {
            var userId = _userManager.GetUserId(User);

            var sureler = await _context.CalismaSureleri
                .Where(x => x.KullaniciId == userId)
                .OrderByDescending(x => x.Baslangic)
                .Take(50)
                .ToListAsync();

            var testler = await _context.OgrenciTestKayitlari
                .Where(x => x.UserId == userId)
                .Include(x => x.Ders)
                .OrderByDescending(x => x.Tarih)
                .Take(15)
                .ToListAsync();

            var sb = new StringBuilder();
            sb.AppendLine("Öğrencinin çalışma ve test verilerine göre analiz yap.");

            foreach (var t in testler)
                sb.AppendLine($"{t.Tarih:dd.MM.yyyy} | {t.Ders?.DersAdi} | Doğru:{t.DogruSayisi}");

            string cevap = await _ollamaService.SoruSor(sb.ToString());

            return View("Analiz", cevap);
        }

        //                    TEST EKLE
        [HttpGet]
        public IActionResult TestEkle()
        {
            ViewBag.Dersler = _context.Dersler
                .OrderBy(d => d.DersAdi)
                .Select(d => new SelectListItem
                {
                    Value = d.Id.ToString(),
                    Text = d.DersAdi
                })
                .ToList();

            return View(new OgrenciTestKaydi());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TestEkle(OgrenciTestKaydi model)
        {
            if (!ModelState.IsValid)
                return View(model);

            model.UserId = _userManager.GetUserId(User);
            model.Tarih = DateTime.Now;

            _context.OgrenciTestKayitlari.Add(model);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Kayitlarim));
        }

        public IActionResult Kayitlarim()
        {
            var userId = _userManager.GetUserId(User);

            var kayitlar = _context.OgrenciTestKayitlari
                .Where(x => x.UserId == userId)
                .Include(x => x.Ders)
                .OrderByDescending(x => x.Tarih)
                .ToList();

            return View(kayitlar);
        }

        public async Task<IActionResult> Profil()
        {
            var ogrenciId = _userManager.GetUserId(User);

            var ogretmenId = await _context.OgretmenOgrenciler
                .Where(x => x.OgrenciId == ogrenciId)
                .Select(x => x.OgretmenId)
                .FirstOrDefaultAsync();

            var kocId = await _context.KocOgrenciler
                .Where(x => x.OgrenciId == ogrenciId)
                .Select(x => x.KocId)
                .FirstOrDefaultAsync();

            var model = new OgrenciProfilViewModel
            {
                OgretmenEmail = ogretmenId == null
                    ? "Atanmış öğretmen yok"
                    : (await _userManager.FindByIdAsync(ogretmenId))?.Email,

                KocEmail = kocId == null
                    ? "Atanmış koç yok"
                    : (await _userManager.FindByIdAsync(kocId))?.Email
            };

            return View(model);
        }
    }
}
