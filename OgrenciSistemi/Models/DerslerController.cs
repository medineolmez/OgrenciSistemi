using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OgrenciSistemi.Data;
using OgrenciSistemi.Models;

namespace OgrenciSistemi.Controllers
{
    [Authorize]
    public class DerslerController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public DerslerController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // -------------------- LİSTELE --------------------
        public async Task<IActionResult> Index()
        {
            var dersler = await _context.Dersler.ToListAsync();
            return View(dersler);
        }

        // -------------------- EKLE --------------------
        public IActionResult Create()
        {
            if (User.IsInRole("Koc"))
                return Unauthorized();

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Ders model)
        {
            if (User.IsInRole("Koc"))
                return Unauthorized();

            model.KullaniciId = _userManager.GetUserId(User);

            _context.Dersler.Add(model);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // -------------------- DÜZENLE --------------------
        public async Task<IActionResult> Edit(int id)
        {
            var ders = await _context.Dersler.FindAsync(id);
            if (ders == null) return NotFound();

            if (User.IsInRole("Ogrenci") &&
                ders.KullaniciId != _userManager.GetUserId(User))
                return Unauthorized();

            return View(ders);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Ders model)
        {
            var eski = await _context.Dersler.AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == model.Id);

            if (eski == null) return NotFound();

            if (User.IsInRole("Ogrenci") &&
                eski.KullaniciId != _userManager.GetUserId(User))
                return Unauthorized();

            _context.Dersler.Update(model);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // -------------------- SİL --------------------
        public async Task<IActionResult> Delete(int id)
        {
            var ders = await _context.Dersler.FindAsync(id);
            if (ders == null) return NotFound();

            if (User.IsInRole("Ogrenci") &&
                ders.KullaniciId != _userManager.GetUserId(User))
                return Unauthorized();

            _context.Dersler.Remove(ders);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Ogrenci")]
        public async Task<IActionResult> Davetlerim()
        {
            var ogrenci = await _userManager.GetUserAsync(User);
            var simdi = DateTime.Now;

            var davetler = await _context.DuelloKatilimlar
                .Include(x => x.Duello)
                    .ThenInclude(d => d.Ders)
                .Where(x =>
                    x.OgrenciId == ogrenci.Id &&
                    x.Duello.AktifMi &&
                    simdi <= x.Duello.BitisTarihi)
                .OrderBy(x => x.Duello.BaslangicTarihi)
                .ToListAsync();

            return View(davetler);
        }

        public async Task<IActionResult> BitenDuellolarim()
        {
            var ogrenciId = _userManager.GetUserId(User);

            var bitenler = await _context.DuelloKatilimlar
                .Include(x => x.Duello)
                    .ThenInclude(d => d.Ders)
                .Where(x =>
                    x.OgrenciId == ogrenciId &&
                    x.Duello.BitisTarihi < DateTime.Now)
                .OrderByDescending(x => x.Duello.BitisTarihi)
                .ToListAsync();

            return View(bitenler);
        }


        

    }
}
