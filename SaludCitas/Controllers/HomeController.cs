using Microsoft.AspNetCore.Mvc;

namespace SaludCitas.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}