using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using OgrenciSistemi.Data;
using OgrenciSistemi.Models;
using Microsoft.EntityFrameworkCore;


namespace OgrenciSistemi.Controllers
{
    [Authorize(Roles = "Koc")]
    public class KocController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public KocController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }
        public IActionResult Index()
        {
            return View();
        }
        public async Task<IActionResult> Ogrenciler()
        {
            var kocId = _userManager.GetUserId(User);

            var ogrenciIds = await _context.KocOgrenciler
                .Where(x => x.KocId == kocId)
                .Select(x => x.OgrenciId)
                .ToListAsync();

            var ogrenciler = await _userManager.Users
                .Where(u => ogrenciIds.Contains(u.Id))
                .ToListAsync();

            return View(ogrenciler);
        }
    }
}
