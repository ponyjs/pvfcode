using Microsoft.AspNetCore.Mvc;

namespace PvfCodeApi.Controllers
{
    public class PvfCodeEditorController : Controller
    {
        public IActionResult Index()
        {
            return Content("asdf");
            return View();
        }

        public IActionResult DiffEditor()
        {
            return View();
        }

        public IActionResult PvfUtilityNewDiffEditor()
        {
            return View();
        }
    }
}