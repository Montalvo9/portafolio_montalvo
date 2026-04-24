using System.Diagnostics;
using System.Net.WebSockets;
using Microsoft.AspNetCore.Mvc;
using portafolio.Models;

namespace portafolio.Controllers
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
            // ViewBag.Nombre = "Luis Alberto Lezama 2"; Esto manda el dato dinamicamente y lo podemos leer desde index
            /*ViewBag.edad = 26; 
            return View("Index", "Luis Alberto Lezama Montalvo");*/

            //CON EL MODELO 
            var persona = new Persona()
            {
                Nombre = "Luis Alberto Montalvo",
                Edad = 26
            }; 
            return View (persona);
        }

        public IActionResult Privacy()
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
