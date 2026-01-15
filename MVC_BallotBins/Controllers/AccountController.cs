using MVC_BallotBins.Models;
using Microsoft.AspNetCore.Mvc;
using MVC_BallotBins.Data;

namespace MVC_BallotBins.Controllers
{
    public class AccountController : Controller
    {
        private readonly BallotBinContext _context;

        public AccountController(BallotBinContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Login()
        {
            if (HttpContext.Session.GetString("Role") == "Admin")
                return RedirectToAction("Index", "Admin");

            return View(new LoginViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = _context.Users
                .FirstOrDefault(u => u.Username == model.Username && u.Password == model.Password);

            if (user == null)
            {
                ViewBag.Error = "Onjuiste gebruikersnaam of wachtwoord.";
                return View(model);
            }

            if (!string.Equals(user.Role, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                ViewBag.Error = "Geen toegang. Alleen admin kan inloggen.";
                return View(model);
            }

            HttpContext.Session.SetString("UserId", user.Id);
            HttpContext.Session.SetString("Username", user.Username);
            HttpContext.Session.SetString("Role", "Admin");

            return RedirectToAction("Index", "Admin");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
