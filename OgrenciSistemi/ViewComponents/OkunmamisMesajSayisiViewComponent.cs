using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OgrenciSistemi.Data;
using System.Security.Claims;

namespace OgrenciSistemi.ViewComponents
{
    public class OkunmamisMesajSayisiViewComponent : ViewComponent
    {
        private readonly ApplicationDbContext _veritabani;

        public OkunmamisMesajSayisiViewComponent(ApplicationDbContext veritabani)
        {
            _veritabani = veritabani;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var kullaniciId = HttpContext.User
                .FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (kullaniciId == null)
                return Content("");

            var okunmamisSayi = await _veritabani.Messages
                .CountAsync(m =>
                    m.ReceiverId == kullaniciId &&
                    !m.IsRead);

            return View(okunmamisSayi);
        }
    }
}

