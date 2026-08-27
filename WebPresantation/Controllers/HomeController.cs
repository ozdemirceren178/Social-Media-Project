using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using WebPresantation.Models;

namespace WebPresantation.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

    }
}
