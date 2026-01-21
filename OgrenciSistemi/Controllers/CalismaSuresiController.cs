using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OgrenciSistemi.Data;
using OgrenciSistemi.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace OgrenciSistemi.Controllers
{
    [Authorize(Roles = "Ogrenci")]
    public class CalismaSuresiController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CalismaSuresiController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        //  LİSTE + ÖZET 
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);

            var sureler = await _context.CalismaSureleri
                .Where(x => x.KullaniciId == userId)
                .OrderByDescending(x => x.Baslangic)
                .ToListAsync();

            var dersler = await _context.Dersler.ToListAsync();
            ViewBag.Dersler = dersler;

            // Aktif çalışma (Dakika == 0 olan son kayıt)
            var aktif = sureler.FirstOrDefault(x => x.Dakika == 0);
            ViewBag.AktifKayitId = aktif?.Id;
            ViewBag.AktifDersId = aktif?.DersId;
            ViewBag.AktifBaslangic = aktif?.Baslangic;

            // TOPLAMLAR
            DateTime today = DateTime.Today;

            // Haftanın başlangıcını Pazartesi kabul edelim
            int fark = (int)today.DayOfWeek - (int)DayOfWeek.Monday;
            if (fark < 0) fark += 7;
            DateTime weekStart = today.AddDays(-fark).Date;

            DateTime monthStart = new DateTime(today.Year, today.Month, 1);

            int gunToplam = sureler
                .Where(x => x.Baslangic.Date == today)
                .Sum(x => x.Dakika);

            int haftaToplam = sureler
                .Where(x => x.Baslangic.Date >= weekStart && x.Baslangic.Date <= today)
                .Sum(x => x.Dakika);

            int ayToplam = sureler
                .Where(x => x.Baslangic.Date >= monthStart && x.Baslangic.Date <= today)
                .Sum(x => x.Dakika);

            ViewBag.GunToplam = gunToplam;
            ViewBag.HaftaToplam = haftaToplam;
            ViewBag.AyToplam = ayToplam;
            var haftaGunSayisi = sureler
             .Where(x => x.Baslangic.Date >= weekStart && x.Dakika > 0)
             .Select(x => x.Baslangic.Date)
             .Distinct()
             .Count();

            ViewBag.HaftaGunSayisi = haftaGunSayisi;

            return View(sureler);
        }

        //  ÇALIŞMAYA BAŞLA 
        [HttpPost]
        public async Task<IActionResult> Baslat(int dersId)
        {
            var userId = _userManager.GetUserId(User);

            // Zaten aktif çalışma varsa yeni başlatma
            bool aktifVarMi = await _context.CalismaSureleri
                .AnyAsync(x => x.KullaniciId == userId && x.Dakika == 0);

            if (!aktifVarMi)
            {
                var kayit = new CalismaSuresi
                {
                    KullaniciId = userId,
                    DersId = dersId,
                    Baslangic = DateTime.Now,
                    Bitis = DateTime.Now,
                    Dakika = 0
                };

                _context.CalismaSureleri.Add(kayit);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }

        //  ÇALIŞMAYI BİTİR 
        [HttpPost]
        public async Task<IActionResult> Bitir()
        {
            var userId = _userManager.GetUserId(User);

            var kayit = await _context.CalismaSureleri
                .Where(x => x.KullaniciId == userId && x.Dakika == 0)
                .OrderByDescending(x => x.Baslangic)
                .FirstOrDefaultAsync();

            if (kayit == null)
            {
                return RedirectToAction("Index");
            }

            kayit.Bitis = DateTime.Now;
            var fark = kayit.Bitis - kayit.Baslangic;
            kayit.Dakika = (int)fark.TotalMinutes;

            // En az 1 dakika yaz
            if (kayit.Dakika <= 0)
                kayit.Dakika = 1;

            _context.CalismaSureleri.Update(kayit);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        //  KAYDI SİL 
        [HttpPost]
        public async Task<IActionResult> Sil(int id)
        {
            var userId = _userManager.GetUserId(User);

            var kayit = await _context.CalismaSureleri
                .FirstOrDefaultAsync(x => x.Id == id && x.KullaniciId == userId);

            if (kayit != null)
            {
                _context.CalismaSureleri.Remove(kayit);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }

        //  GEÇMİŞ ÇALIŞMALAR 
        public async Task<IActionResult> Gecmis()
        {
            var userId = _userManager.GetUserId(User);

            var sureler = await _context.CalismaSureleri
                .Where(x => x.KullaniciId == userId && x.Dakika > 0)   // sadece bitmiş çalışmalar
                .OrderByDescending(x => x.Baslangic)
                .ToListAsync();

            var dersler = await _context.Dersler.ToListAsync();
            ViewBag.Dersler = dersler;

            return View(sureler);
        }

        //  ÇALIŞMA SKORU ÖZET 
        public async Task<IActionResult> Skor()
        {
            var userId = _userManager.GetUserId(User);

            var sureler = await _context.CalismaSureleri
                .Where(x => x.KullaniciId == userId)
                .ToListAsync();

            DateTime today = DateTime.Today;

            // Haftanın başlangıcı (Pazartesi)
            int fark = (int)today.DayOfWeek - (int)DayOfWeek.Monday;
            if (fark < 0) fark += 7;
            DateTime weekStart = today.AddDays(-fark).Date;

            DateTime monthStart = new DateTime(today.Year, today.Month, 1);

            int gunToplam = sureler
                .Where(x => x.Baslangic.Date == today)
                .Sum(x => x.Dakika);

            int haftaToplam = sureler
                .Where(x => x.Baslangic.Date >= weekStart && x.Baslangic.Date <= today)
                .Sum(x => x.Dakika);

            int ayToplam = sureler
                .Where(x => x.Baslangic.Date >= monthStart && x.Baslangic.Date <= today)
                .Sum(x => x.Dakika);

            ViewBag.GunToplam = gunToplam;
            ViewBag.HaftaToplam = haftaToplam;
            ViewBag.AyToplam = ayToplam;
            var sonCalisma = sureler
    .Where(x => x.Dakika > 0)
    .OrderByDescending(x => x.Bitis)
    .FirstOrDefault();

            if (sonCalisma != null)
            {
                var dersAdi = await _context.Dersler
                    .Where(d => d.Id == sonCalisma.DersId)
                    .Select(d => d.DersAdi)
                    .FirstOrDefaultAsync();

                ViewBag.SonAktivite = $"{dersAdi} - {sonCalisma.Dakika} dk";
                ViewBag.SonAktiviteTarih = sonCalisma.Bitis.ToString("dd.MM.yyyy HH:mm");
            }
            else
            {
                ViewBag.SonAktivite = "Henüz çalışma yok";
                ViewBag.SonAktiviteTarih = "-";
            }

            return View();
        }

        //  GRAFİKLERİM (HAFTALIK + AYLIK) 
        public async Task<IActionResult> Grafiklerim()
        {
            var userId = _userManager.GetUserId(User);
            var bugun = DateTime.Today;

            // Bu öğrencinin tüm çalışma kayıtları
            var calismalar = await _context.CalismaSureleri
                .Where(s => s.KullaniciId == userId)
                .ToListAsync();

            /*  HAFTALIK  */

            // Pazartesi başlangıç olacak şekilde haftanın ilk günü
            int diff = (7 + (int)bugun.DayOfWeek - (int)DayOfWeek.Monday) % 7;
            var haftaBasi = bugun.AddDays(-diff).Date;   // Pazartesi
            var haftaSonu = haftaBasi.AddDays(7);        // +7 gün 

            string[] haftalikGunler = { "Pzt", "Salı", "Çar", "Per", "Cum", "Cmt", "Paz" };
            int[] haftalikDakikalar = new int[7];

            var haftaKayitlari = calismalar
                .Where(s => s.Baslangic.Date >= haftaBasi &&
                            s.Baslangic.Date < haftaSonu)
                .ToList();

            foreach (var s in haftaKayitlari)
            {
                // DayOfWeek: Sunday=0, Monday=1 
                int idx = ((int)s.Baslangic.DayOfWeek + 6) % 7;
                haftalikDakikalar[idx] += s.Dakika;
            }

            int toplamHaftaDakika = haftalikDakikalar.Sum();
            double toplamHaftaSaat = toplamHaftaDakika / 60.0;

            /*  AYLIK  */

            var ayBasi = new DateTime(bugun.Year, bugun.Month, 1);
            var aySonu = ayBasi.AddMonths(1);

            int daysInMonth = DateTime.DaysInMonth(bugun.Year, bugun.Month);

            string[] aylikGunler = Enumerable.Range(1, daysInMonth)
                                             .Select(d => d.ToString())
                                             .ToArray();
            int[] aylikDakikalar = new int[daysInMonth];

            var ayKayitlari = calismalar
                .Where(s => s.Baslangic.Date >= ayBasi &&
                            s.Baslangic.Date < aySonu)
                .ToList();

            foreach (var s in ayKayitlari)
            {
                int gun = s.Baslangic.Day;   // 1..daysInMonth
                aylikDakikalar[gun - 1] += s.Dakika;
            }

            int toplamAyDakika = aylikDakikalar.Sum();
            double toplamAySaat = toplamAyDakika / 60.0;

            // Toplamları ViewBag ile gönder
            ViewBag.ToplamHaftaDakika = toplamHaftaDakika;
            ViewBag.ToplamHaftaSaat = Math.Round(toplamHaftaSaat, 1);

            ViewBag.ToplamAyDakika = toplamAyDakika;
            ViewBag.ToplamAySaat = Math.Round(toplamAySaat, 1);

            // ViewModel’i doldur
            var model = new CalismaGrafiklerViewModel
            {
                HaftalikGunler = haftalikGunler,
                HaftalikDakikalar = haftalikDakikalar,
                AylikGunler = aylikGunler,
                AylikDakikalar = aylikDakikalar
            };

            return View(model);
        }
        public IActionResult Odak()
        {
            return View();
        }

    }
}
