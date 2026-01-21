using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using OgrenciSistemi.Models;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using OgrenciSistemi.Data;


namespace OgrenciSistemi.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        private readonly ApplicationDbContext _context;


        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            ApplicationDbContext context)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _context = context;
        }


        // REGISTER GET
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // REGISTER POST
        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // 1) Aynı email zaten başvuru yapmış mı?
            if (_context.PendingUsers.Any(x => x.Email == model.Email))
            {
                ModelState.AddModelError("", "Bu email ile zaten bir kayıt başvurusu yapılmış.");
                return View(model);
            }

            // 2) Email kullanıcı tablosunda var mı?
            if (await _userManager.FindByEmailAsync(model.Email) != null)
            {
                ModelState.AddModelError("", "Bu email ile zaten bir kullanıcı kayıtlı.");
                return View(model);
            }

            // 3) Kullanıcıyı hemen oluşturma PendingUser tablosuna ekle
            var pending = new PendingUser
            {
                Ad = model.Ad,
                Soyad = model.Soyad,
                Email = model.Email,
                Sifre = model.Password,
                Role = model.SelectedRole,
                BasvuruTarihi = DateTime.Now
            };

            _context.PendingUsers.Add(pending);
            await _context.SaveChangesAsync();

            // 4) Kullanıcıya mesaj göster
            TempData["Mesaj"] = "Kayıt başvurunuz alınmıştır. Admin onayladıktan sonra giriş yapabilirsiniz.";

            return RedirectToAction("Login", "Account");
        }


        // LOGIN GET
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // LOGIN POST
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var sonuc = await _signInManager.PasswordSignInAsync(
                model.Email,
                model.Password,
                false,
                false
            );

            if (sonuc.Succeeded)
            {
                var kullanici = await _userManager.FindByEmailAsync(model.Email);

                if (await _userManager.IsInRoleAsync(kullanici, "Admin"))
                    return RedirectToAction("Index", "Admin");

                if (await _userManager.IsInRoleAsync(kullanici, "Ogretmen"))
                    return RedirectToAction("Index", "Ogretmen");

                if (await _userManager.IsInRoleAsync(kullanici, "Koc"))
                    return RedirectToAction("Index", "Koc");

                return RedirectToAction("Index", "Ogrenci");
            }

            ModelState.AddModelError("", "E-posta veya şifre yanlış!");
            return View(model);
        }

        // LOGOUT
        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }
    }
}
