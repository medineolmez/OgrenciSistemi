using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OgrenciSistemi.Data;
using OgrenciSistemi.Models;

namespace OgrenciSistemi.Controllers
{
    [Authorize(Roles = "Ogrenci")]
    public class CalismaPlaniController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CalismaPlaniController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // --------- LİSTE ---------
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);

            var planlar = await _context.CalismaPlanlari
                .Where(p => p.KullaniciId == userId)
                .ToListAsync();

            var dersler = await _context.Dersler.ToListAsync();
            ViewBag.Dersler = dersler;

            return View(planlar);
        }

        // --------- YENİ PLAN OLUŞTUR (GET) ---------
        public IActionResult Create()
        {
            // Öğrenci TÜM dersler için plan yapabilsin
            var dersler = _context.Dersler.ToList();
            ViewBag.Dersler = dersler;

            return View();
        }

        // --------- YENİ PLAN OLUŞTUR (POST) ---------
        [HttpPost]
        public async Task<IActionResult> Create(CalismaPlani model)
        {
            var userId = _userManager.GetUserId(User);
            model.KullaniciId = userId;

            _context.CalismaPlanlari.Add(model);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        // --------- DÜZENLE (GET) ---------
        public async Task<IActionResult> Edit(int id)
        {
            var plan = await _context.CalismaPlanlari.FindAsync(id);
            if (plan == null) return NotFound();

            // Sadece sahibi düzenlesin
            if (plan.KullaniciId != _userManager.GetUserId(User))
                return Unauthorized();

            ViewBag.Dersler = _context.Dersler.ToList();
            return View(plan);
        }

        // --------- DÜZENLE (POST) ---------
        [HttpPost]
        public async Task<IActionResult> Edit(int id, CalismaPlani model)
        {
            var userId = _userManager.GetUserId(User);

            var plan = await _context.CalismaPlanlari
                .FirstOrDefaultAsync(p => p.Id == id && p.KullaniciId == userId);

            if (plan == null) return Unauthorized();

            // alanları güncelle
            plan.DersId = model.DersId;
            plan.Gun = model.Gun;
            plan.BaslamaSaati = model.BaslamaSaati;
            plan.BitisSaati = model.BitisSaati;

            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        // --------- SİL (POST) ---------
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = _userManager.GetUserId(User);

            var plan = await _context.CalismaPlanlari
                .FirstOrDefaultAsync(p => p.Id == id && p.KullaniciId == userId);

            if (plan == null) return Unauthorized();

            _context.CalismaPlanlari.Remove(plan);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }
    }
}
