using Microsoft.AspNetCore.Mvc;
using RouteCalculator.Models;
using System.Diagnostics;

namespace RouteCalculator.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Add(int x, int y)
        {
            int result = x + y;
            return View("Calc", result);
        }
        public IActionResult Mul(int x, int y) =>
            View("Calc", x * y);
        public IActionResult Sub(int x, int y) =>
            View("Calc", x - y);
        public IActionResult Div(double x, double y)
        {
            if (y == 0)
            {
                return BadRequest("Ділення на нуль заборонено.");
            }
            return View("Calc", x / y);
        }
    }
}
