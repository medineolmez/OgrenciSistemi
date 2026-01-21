using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

using OgrenciSistemi.Data;
using OgrenciSistemi.Models;
using OgrenciSistemi.Services;

namespace OgrenciSistemi.Controllers
{
    [Authorize]
    public class AnalizController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly OllamaService _ollamaService;

        public AnalizController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            OllamaService ollamaService)
        {
            _context = context;
            _userManager = userManager;
            _ollamaService = ollamaService;
        }

        public async Task<IActionResult> Index(string ogrId = null)
        {
            string currentUserId = _userManager.GetUserId(User);

            if (User.IsInRole("Ogrenci"))
            {
                ogrId = currentUserId;
            }
            else
            {
                if (User.IsInRole("Admin") && ogrId == null)
                    return Content("Öğrenci seçilmedi.");

                if (User.IsInRole("Ogretmen") &&
                    !_context.OgretmenOgrenciler.Any(x => x.OgretmenId == currentUserId && x.OgrenciId == ogrId))
                    return Unauthorized();

                if (User.IsInRole("Koc") &&
                    !_context.KocOgrenciler.Any(x => x.KocId == currentUserId && x.OgrenciId == ogrId))
                    return Unauthorized();
            }

            var testler = _context.OgrenciTestKayitlari.Where(x => x.UserId == ogrId).ToList();
            var sureler = _context.CalismaSureleri.Where(x => x.KullaniciId == ogrId).ToList();
            var plan = _context.CalismaPlanlari.Where(x => x.KullaniciId == ogrId).ToList();

            // DİL 
            string prompt = $@"
SEN BİR TÜRK EĞİTİM KOÇUSUN.
ÇIKTI DİLİ SADECE TÜRKÇE OLACAK.
İNGİLİZCE TEK KELİME BİLE KULLANMA.

Aşağıdaki öğrenci verilerine göre PROFESYONEL ve ANLAŞILIR bir analiz yaz.

--- TESTLER ---
{JsonSerializer.Serialize(testler)}

--- ÇALIŞMA SÜRELERİ ---
{JsonSerializer.Serialize(sureler)}

--- ÇALIŞMA PLANI ---
{JsonSerializer.Serialize(plan)}

Başlıklar kullan:
1. Genel Değerlendirme
2. Güçlü Yönler
3. Geliştirilmesi Gereken Alanlar
4. Test Performansı
5. Öneriler
";

            string analiz = await _ollamaService.SoruSor(prompt);

            string turkceyeCevirPrompt = $@"
AŞAĞIDAKİ METNİ SADECE VE SADECE TÜRKÇEYE ÇEVİR.

KURALLAR:
- YENİ CÜMLE EKLEME
- YORUM YAPMA
- ANALİZ ETME
- SADECE ÇEVİR
- TEK KELİME İNGİLİZCE BIRAKMA

METİN:
{analiz}
";


            analiz = await _ollamaService.SoruSor(turkceyeCevirPrompt);

            _context.OgrenciAnalizler.Add(new OgrenciAnaliz
            {
                OgrenciId = ogrId,
                AnalizMetni = analiz
            });
            _context.SaveChanges();

            return View("Index", analiz);
        }

        [HttpGet]
        public IActionResult SonAnaliz(string ogrId = null)
        {
            string currentUserId = _userManager.GetUserId(User);

            if (User.IsInRole("Ogrenci"))
                ogrId = currentUserId;

            if (string.IsNullOrEmpty(ogrId))
                return Content("Öğrenci seçilmedi.");

            // Yetki kontrolü (admin dışında)
            if (User.IsInRole("Ogretmen") &&
                !_context.OgretmenOgrenciler.Any(x => x.OgretmenId == currentUserId && x.OgrenciId == ogrId))
                return Unauthorized();

            if (User.IsInRole("Koc") &&
                !_context.KocOgrenciler.Any(x => x.KocId == currentUserId && x.OgrenciId == ogrId))
                return Unauthorized();

            var analiz = _context.OgrenciAnalizler
                .Where(x => x.OgrenciId == ogrId)
                .OrderByDescending(x => x.Tarih)
                .FirstOrDefault();

            if (analiz == null)
                return Content("Bu öğrenci için daha önce yapılmış analiz bulunamadı.");

            return View("Index", analiz.AnalizMetni);
        }

    }
}
