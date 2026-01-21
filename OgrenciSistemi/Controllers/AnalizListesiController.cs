using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OgrenciSistemi.Data;
using Microsoft.AspNetCore.Identity;
using OgrenciSistemi.Models;

namespace OgrenciSistemi.Controllers
{
    [Authorize(Roles = "Admin,Ogretmen,Koc")]
    public class AnalizListesiController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public AnalizListesiController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public IActionResult Index()
        {
            // Oturumdaki kullanıcının ID'si
            string currentUserId = _userManager.GetUserId(User);

            List<string> ogrenciIdList = new();

            // === ADMIN: tüm öğrencileri görür ===
            if (User.IsInRole("Admin"))
            {
                ogrenciIdList = _context.UserRoles
            .Where(ur => ur.RoleId == "7ace3244-9c4c-43a8-97de-7ad1af1a47d3")   // Öğrenci rolünün gerçek ID'si
            .Select(ur => ur.UserId)
            .ToList();
            }
            // === ÖĞRETMEN ===
            else if (User.IsInRole("Ogretmen"))
            {
                ogrenciIdList = _context.OgretmenOgrenciler
                    .Where(x => x.OgretmenId == currentUserId)
                    .Select(x => x.OgrenciId)
                    .ToList();
            }
            // === KOÇ ===
            else if (User.IsInRole("Koc"))
            {
                ogrenciIdList = _context.KocOgrenciler
                    .Where(x => x.KocId == currentUserId)
                    .Select(x => x.OgrenciId)
                    .ToList();
            }

            // Öğrenci bilgilerini yükle
            var ogrenciler = _context.Users
                .Where(x => ogrenciIdList.Contains(x.Id))
                .ToList();

            return View(ogrenciler);
        }
    }
}
