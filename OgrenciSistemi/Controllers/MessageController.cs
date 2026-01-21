using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OgrenciSistemi.Data;
using OgrenciSistemi.Models;
using OgrenciSistemi.Models.ViewModels;
using OgrenciSistemi.Services;
using System.Security.Claims;

namespace OgrenciSistemi.Controllers
{
    [Authorize]
    [Route("[controller]/[action]")]
    public class MessageController : Controller
    {
        private readonly ApplicationDbContext _veritabani;
        private readonly MessageService _mesajServisi;
        private readonly UserManager<ApplicationUser> _userManager;

        public MessageController(
            ApplicationDbContext veritabani,
            MessageService mesajServisi,
            UserManager<ApplicationUser> userManager)
        {
            _veritabani = veritabani;
            _mesajServisi = mesajServisi;
            _userManager = userManager;
        }

        //  GELEN MESAJLAR
        public async Task<IActionResult> Inbox()
        {
            var kullaniciId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var gelenMesajlar = await _veritabani.Messages
                .Where(m => m.ReceiverId == kullaniciId)
                .Include(m => m.Sender)
                .OrderByDescending(m => m.SentDate)
                .ToListAsync();

            return View(gelenMesajlar);
        }

        //  MESAJ GÖNDER (KİŞİ SEÇİM EKRANI)
        public async Task<IActionResult> Send()
        {
            var kullanici = await _userManager.GetUserAsync(User);

            var kisiler =
                await _mesajServisi.MesajlasilabilirKullanicilariGetirAsync(kullanici);

            return View(kisiler);
        }

        //  MESAJ GÖNDER (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Send(string aliciId, string mesajIcerigi)
        {
            var gonderen = await _userManager.GetUserAsync(User);
            var alici = await _userManager.FindByIdAsync(aliciId);

            if (gonderen == null || alici == null)
                return NotFound();

            //  ÖĞRENCİ  ADMİN MESAJ ATAMAZ
            if (
                await _userManager.IsInRoleAsync(gonderen, "Ogrenci") &&
                await _userManager.IsInRoleAsync(alici, "Admin")
            )
            {
                return Forbid();
            }

            var izinliKisiler =
                await _mesajServisi.MesajlasilabilirKullanicilariGetirAsync(gonderen);

            if (!izinliKisiler.Any(x => x.Id == aliciId))
                return Unauthorized();

            var yeniMesaj = new Message
            {
                SenderId = gonderen.Id,
                ReceiverId = aliciId,
                Content = mesajIcerigi,
                SentDate = DateTime.Now,
                IsRead = false
            };

            _veritabani.Messages.Add(yeniMesaj);
            await _veritabani.SaveChangesAsync();

            return RedirectToAction("Chat", new { kisiId = aliciId });
        }

        public async Task<IActionResult> Chat(string kisiId)
        {
            var benimId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(kisiId))
                return NotFound();

            var karsiKisi = await _veritabani.Users
                .FirstOrDefaultAsync(x => x.Id == kisiId);

            if (karsiKisi == null)
                return NotFound();

            //  Okunmamış mesajları OKUNDU yap (SADECE BU SOHBET)
            var okunmamislar = await _veritabani.Messages
                .Where(m => m.SenderId == kisiId &&
                            m.ReceiverId == benimId &&
                            !m.IsRead)
                .ToListAsync();

            foreach (var msg in okunmamislar)
                msg.IsRead = true;

            await _veritabani.SaveChangesAsync();

            //  Sohbet mesajları
            var mesajlar = await _veritabani.Messages
                .Where(m =>
                    (m.SenderId == benimId && m.ReceiverId == kisiId) ||
                    (m.SenderId == kisiId && m.ReceiverId == benimId))
                .OrderBy(m => m.SentDate)
                .ToListAsync();

            ViewBag.KarsiKisi = karsiKisi;

            return View(mesajlar);
        }


    }
}
