using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using OgrenciSistemi.Models;

namespace OgrenciSistemi.Controllers
{
    [Authorize(Roles = "Admin")] // Sadece Admin girsin
    public class KullanicilarController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public KullanicilarController(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }


        // KULLANICI LİSTESİ
        public async Task<IActionResult> Index()
        {
            var users = _userManager.Users
                .OrderBy(u => u.Email).ToList();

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

            return View(model);
        }

        // KULLANICI SİL (GET: onay sayfası istersem; şimdilik direkt POST kullanacağız)
        [HttpPost]
        public async Task<IActionResult> Sil(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user != null)
            {
                await _userManager.DeleteAsync(user);
            }

            return RedirectToAction("Index");
        }

        // ROL ATAMA (GET)
        public async Task<IActionResult> RolAta(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            var roles = _roleManager.Roles.ToList();

            ViewBag.Kullanici = user;
            return View(roles);
        }

        // ROL ATAMA (POST)
        [HttpPost]
        public async Task<IActionResult> RolAta(string kullaniciId, string rol)
        {
            var user = await _userManager.FindByIdAsync(kullaniciId);
            if (user == null) return NotFound();

            // Rol yoksa oluştur
            if (!await _roleManager.RoleExistsAsync(rol))
            {
                await _roleManager.CreateAsync(new IdentityRole(rol));
            }

            // Kullanıcı zaten bu roldeyse tekrar ekleme
            if (!await _userManager.IsInRoleAsync(user, rol))
            {
                await _userManager.AddToRoleAsync(user, rol);
            }

            return RedirectToAction(nameof(Index));
        }

        // YENİ KULLANICI OLUŞTUR (GET)
        public IActionResult Yeni()
        {
            return View();
        }

        // YENİ KULLANICI OLUŞTUR (POST)
        [HttpPost]
        public async Task<IActionResult> Yeni(string email, string sifre)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(sifre))
            {
                ViewBag.Hata = "Email ve şifre boş olamaz.";
                return View();
            }

            var yeniKullanici = new ApplicationUser
            {
                Email = email,
                UserName = email
            };

            var sonuc = await _userManager.CreateAsync(yeniKullanici, sifre);

            if (sonuc.Succeeded)
            {
                return RedirectToAction("Index");
            }

            ViewBag.Hata = "Kullanıcı oluşturulamadı.";
            return View();
        }

    }
}
