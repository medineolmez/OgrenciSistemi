using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OgrenciSistemi.Data;

namespace OgrenciSistemi.ViewComponents
{
    public class BekleyenKayitSayisiViewComponent : ViewComponent
    {
        private readonly ApplicationDbContext _context;

        public BekleyenKayitSayisiViewComponent(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            int sayi = await _context.PendingUsers.CountAsync();
            return View(sayi);
        }
    }
}
