using System.Diagnostics;
using CarHub.Models;
using Microsoft.AspNetCore.Mvc;

namespace CarHub.Controllers
{
    /// <summary>
    /// Kontroler obsługujący główne strony aplikacji (strona główna, polityka prywatności, błędy)
    /// </summary>
    public class HomeController : Controller
    {
        // Logger - służy do zapisywania logów (informacji diagnostycznych) w aplikacji
        private readonly ILogger<HomeController> _logger;

        /// <summary>
        /// Konstruktor - dependency injection dostarcza ILogger
        /// </summary>
        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// Akcja wyświetlająca stronę główną aplikacji
        /// </summary>
        public IActionResult Index()
        {
            return View(); // Zwraca widok Index.cshtml z folderu Views/Home
        }

        /// <summary>
        /// Akcja wyświetlająca politykę prywatności
        /// </summary>
        public IActionResult Privacy()
        {
            return View(); // Zwraca widok Privacy.cshtml
        }

        /// <summary>
        /// Akcja wyświetlająca stronę błędu
        /// ResponseCache - zapobiega cache'owaniu strony z błędem
        /// </summary>
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            // Tworzy model z ID żądania (przydatne do debugowania)
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}
