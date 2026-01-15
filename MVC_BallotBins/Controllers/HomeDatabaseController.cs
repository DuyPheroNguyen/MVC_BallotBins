using MVC_BallotBins.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace MVC_BallotBins.Controllers
{
    public class HomeDatabaseController : Controller
    {
        public IActionResult Index()
        {
            return View();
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