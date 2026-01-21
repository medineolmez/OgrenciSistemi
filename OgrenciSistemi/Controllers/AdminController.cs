using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using OgrenciSistemi.Data;
using OgrenciSistemi.Models;

namespace OgrenciSistemi.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;

        public AdminController(UserManager<ApplicationUser> userManager, ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Kullanicilar()
        {
            var users = _userManager.Users.ToList();
            var model = new List<KullaniciListeViewModel>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);

                model.Add(new KullaniciListeViewModel
                {
                    Id = user.Id,
                    Email = user.Email,
                    Roles = roles.ToList()
                });
            }

            List<string> roleOrder = new List<string> { "Admin", "Koc", "Ogretmen", "Ogrenci" };

            model = model
                .OrderBy(u => roleOrder.IndexOf(u.Roles.FirstOrDefault() ?? ""))
                .ThenBy(u => u.Email)
                .ToList();

            return View(model);
        }

        public IActionResult BekleyenKayitlar()
        {
            var liste = _context.PendingUsers.OrderByDescending(x => x.BasvuruTarihi).ToList();
            return View(liste);
        }


        public async Task<IActionResult> Onayla(int id)
        {
            var basvuru = _context.PendingUsers.FirstOrDefault(x => x.Id == id);
            if (basvuru == null)
                return NotFound();

            var yeni = new ApplicationUser
            {
                UserName = basvuru.Email,
                Email = basvuru.Email,
                Ad = basvuru.Ad,
                Soyad = basvuru.Soyad,
                Role = basvuru.Role
            };

            var sonuc = await _userManager.CreateAsync(yeni, basvuru.Sifre);

            if (sonuc.Succeeded)
            {
                await _userManager.AddToRoleAsync(yeni, basvuru.Role);

                _context.PendingUsers.Remove(basvuru);
                await _context.SaveChangesAsync();

                TempData["Mesaj"] = "Kullanıcı başarıyla onaylandı.";
            }
            else
            {
                TempData["Mesaj"] = "Hata oluştu. Kullanıcı oluşturulamadı.";
            }

            return RedirectToAction("BekleyenKayitlar");
        }

        public IActionResult Reddet(int id)
        {
            var basvuru = _context.PendingUsers.FirstOrDefault(x => x.Id == id);
            if (basvuru == null)
                return NotFound();

            _context.PendingUsers.Remove(basvuru);
            _context.SaveChanges();

            TempData["Mesaj"] = "Kayıt isteği reddedildi.";
            return RedirectToAction("BekleyenKayitlar");
        }
    }
}
