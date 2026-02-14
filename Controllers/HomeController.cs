using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WiproWeb.Models;

namespace WiproWeb.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            ViewBag.Message = "Welcome to Web Application";
            ViewData["Display"] = "This is going to help yo buil application";
            TempData["Show"] = "Can see the msg";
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
