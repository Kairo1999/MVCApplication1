using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MVCApplication.Models;

namespace MVCApplication.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }
        // když se uživatel dostane na stránku tak se jako první musí pøihlásit
        public IActionResult Index()
        {
            var isLoggedIn = HttpContext.Session.GetString("user");
            if (string.IsNullOrEmpty(isLoggedIn))
            {
                // musí být zmìnìno na Auth //localhost:7162/Auth/Login
                return RedirectToAction("Login", "Auth");
            }

            ViewBag.SessionUser = isLoggedIn;
            return View("Index1");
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
