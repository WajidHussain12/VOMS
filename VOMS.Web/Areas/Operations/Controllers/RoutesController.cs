using Microsoft.AspNetCore.Mvc;

namespace VOMS.Web.Areas.Operations.Controllers
{
    public class RoutesController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Details()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Performance()
        {
            return View();
        }
    }
}
