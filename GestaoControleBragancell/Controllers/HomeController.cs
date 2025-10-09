using System.Diagnostics;
using GestaoControleBragancell.Models;
using Microsoft.AspNetCore.Mvc;

namespace GestaoControleBragancell.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index() {
            return View();
        }
        public IActionResult Privacy()
        {
            return View();
        }
        public IActionResult PainelControle()
        {
            return View();
        }

    }
}
