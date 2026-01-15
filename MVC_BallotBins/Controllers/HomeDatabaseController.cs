using BallotBinMVC.Models;
using Microsoft.AspNetCore.Mvc;
using MVC_BallotBins.Models;
using System.Diagnostics;

namespace BallotBinMVC.Controllers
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