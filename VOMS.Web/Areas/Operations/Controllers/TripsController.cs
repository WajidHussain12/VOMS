using Microsoft.AspNetCore.Mvc;

namespace VOMS.Web.Areas.Operations.Controllers
{
    public class TripsController : Controller
    {
        [HttpGet]
        public IActionResult Active()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Completed()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Details()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
    }
}
