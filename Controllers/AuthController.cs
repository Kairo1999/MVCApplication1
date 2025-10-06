using Microsoft.AspNetCore.Mvc;
using MVCApplication.Data;
using MVCApplication.Models;
using System.Reflection.Metadata.Ecma335;
using System.Text.Json;

namespace MVCApplication.Controllers
{
    public class AuthController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AuthController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Vypis()
        {
            var uzivatele = _context.Uzivatele.ToList();
            return View(uzivatele);
        }

        //vrací samotný html formulář
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }


        // vrací se při odeslání
        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            //vyhledá jestli existuje uživatel s daným emailem a heslem
           //bývalé přihlašování var uzivatel = AuthController.Uzivatele
           var uzivatel = _context.Uzivatele
                .FirstOrDefault(u => u.Email == model.Email && u.Heslo == model.Heslo);

            //neexistuje uživatel
            if (uzivatel == null)
            {
                ModelState.AddModelError(string.Empty, "Neplatný e-mail nebo heslo.");
                return View(model);
            }

            // když se uživatel úspěšně přihlásí, uloží se
            HttpContext.Session.SetString("user", uzivatel.Email);

            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // Uložit do DB
            var novyUzivatel = new User
            {
                Email = model.Email,
                Heslo = model.Heslo
            };

            _context.Uzivatele.Add(novyUzivatel);
            _context.SaveChanges();

            return RedirectToAction("Login", "Auth");
        }
        //pamatuje si uživatele
        public static List<User> Uzivatele = new List<User>();

        //tato cesta si bude pamatovat všechny registrované uživatele
        private static string cesta = "Data/uzivatele.json";

        //tato metoda děla že si pamatuje seznam uživatlů ve formátu JSON
        private void UlozUzivatele()
        {
            var json = JsonSerializer.Serialize(Uzivatele);
            System.IO.File.WriteAllText(cesta, json);
        }

        //tato metoda načte celý obsah souboru cestu a uloží ho do proměnné JSON
        private void NactiUzivatele()
        {
            var json = System.IO.File.ReadAllText(cesta);
            Uzivatele = JsonSerializer.Deserialize<List<User>>(json) ?? new List<User>();
        }
    }
}
