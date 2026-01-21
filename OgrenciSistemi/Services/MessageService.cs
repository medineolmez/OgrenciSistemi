using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OgrenciSistemi.Data;
using OgrenciSistemi.Models;
using OgrenciSistemi.Models.ViewModels;

namespace OgrenciSistemi.Services
{
    public class MessageService
    {
        private readonly ApplicationDbContext _veritabani;
        private readonly UserManager<ApplicationUser> _userManager;

        public MessageService(
            ApplicationDbContext veritabani,
            UserManager<ApplicationUser> userManager)
        {
            _veritabani = veritabani;
            _userManager = userManager;
        }

        public async Task<List<MesajKisiViewModel>> MesajlasilabilirKullanicilariGetirAsync(
            ApplicationUser girisYapanKullanici)
        {
            var sonuc = new List<MesajKisiViewModel>();

            // 🔹 Tüm kullanıcıları RAM'e al (EF burada biter)
            var tumKullanicilar = await _veritabani.Users
                .Where(x => x.Id != girisYapanKullanici.Id)
                .ToListAsync();

            var girisYapanRoller =
                await _userManager.GetRolesAsync(girisYapanKullanici);

            foreach (var kullanici in tumKullanicilar)
            {
                var roller = await _userManager.GetRolesAsync(kullanici);
                bool eklenebilir = false;

                //  ADMIN → herkes
                if (girisYapanRoller.Contains("Admin"))
                {
                    eklenebilir = true;
                }

                //  ÖĞRENCİ → kendi öğretmeni + koçu
                else if (girisYapanRoller.Contains("Ogrenci"))
                {
                    var ogretmeniVarMi = await _veritabani.OgretmenOgrenciler
                        .AnyAsync(x =>
                            x.OgrenciId == girisYapanKullanici.Id &&
                            x.OgretmenId == kullanici.Id);

                    var kocuVarMi = await _veritabani.KocOgrenciler
                        .AnyAsync(x =>
                            x.OgrenciId == girisYapanKullanici.Id &&
                            x.KocId == kullanici.Id);

                    if (ogretmeniVarMi || kocuVarMi)
                        eklenebilir = true;
                }

                //  ÖĞRETMEN → kendi öğrencileri + koçlar + admin
                else if (girisYapanRoller.Contains("Ogretmen"))
                {
                    var ogrencisiMi = await _veritabani.OgretmenOgrenciler
                        .AnyAsync(x =>
                            x.OgretmenId == girisYapanKullanici.Id &&
                            x.OgrenciId == kullanici.Id);

                    if (
                        ogrencisiMi ||
                        roller.Contains("Koc") ||
                        roller.Contains("Admin")
                    )
                    {
                        eklenebilir = true;
                    }
                }

                //  KOÇ → kendi öğrencileri + öğretmenler + admin
                else if (girisYapanRoller.Contains("Koc"))
                {
                    var ogrencisiMi = await _veritabani.KocOgrenciler
                        .AnyAsync(x =>
                            x.KocId == girisYapanKullanici.Id &&
                            x.OgrenciId == kullanici.Id);

                    if (
                        ogrencisiMi ||
                        roller.Contains("Ogretmen") ||
                        roller.Contains("Admin")
                    )
                    {
                        eklenebilir = true;
                    }
                }

                if (eklenebilir)
                {
                    sonuc.Add(new MesajKisiViewModel
                    {
                        Id = kullanici.Id,
                        AdSoyad = $"{kullanici.Ad} {kullanici.Soyad}",
                        Email = kullanici.Email
                    });
                }
            }

            return sonuc;
        }
    }
}
