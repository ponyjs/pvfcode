using Microsoft.AspNetCore.Mvc;

namespace PvfCodeApi.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
