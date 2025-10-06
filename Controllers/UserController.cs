using Microsoft.AspNetCore.Mvc;

namespace MVCApplication.Controllers
{
    public class UserController : Controller
    {
        public IActionResult Profile()
        {
            // Získání emailu z session
            var email = HttpContext.Session.GetString("Uzivatel");

            //pokud uživatel není přihlášen, přeměruj na login
            if (string.IsNullOrEmpty(email))
            {
                return RedirectToAction("Login", "Auth");
            }

            // uložení emailu do ViewBag aby si ho uživatel mohl zobrazit
            ViewBag.Email = email;

            return View();
        }
    }
}
