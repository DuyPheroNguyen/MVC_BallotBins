using Microsoft.AspNetCore.Mvc;

namespace MVC_BallotBins.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Login", "Account");

            return View();
        }
    }
}
