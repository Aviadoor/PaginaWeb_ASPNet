using MiApp_Videojuego.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace MiApp_Videojuego.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
        public IActionResult Contenido_Exclusivo()
        {
            return View();
        }
        public IActionResult Resenias()
        {
            return View();
        }
        public IActionResult Catalogo()
        {
            return View();
        }
        public IActionResult Formulario()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}