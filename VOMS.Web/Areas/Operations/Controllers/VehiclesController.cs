using Microsoft.AspNetCore.Mvc;

namespace VOMS.Web.Areas.Operations.Controllers
{
    public class VehiclesController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Details()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Status()
        {
            return View();
        }
    }
}
