using Microsoft.AspNetCore.Mvc;
using OgrenciSistemi.Services;
using System.Threading.Tasks;

namespace OgrenciSistemi.Controllers
{
    public class AIController : Controller
    {
        private readonly OllamaService _ollamaService;

        public AIController(OllamaService ollamaService)
        {
            _ollamaService = ollamaService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Index(string prompt)
        {
            if (string.IsNullOrWhiteSpace(prompt))
            {
                ViewBag.Response = "Lütfen bir soru yazın.";
                return View();
            }

            string cevap = await _ollamaService.SoruSor(prompt);
            ViewBag.Response = cevap;

            return View();
        }
    }
}
