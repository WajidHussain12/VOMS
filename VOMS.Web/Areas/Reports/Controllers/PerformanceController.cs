using Microsoft.AspNetCore.Mvc;

namespace VOMS.Web.Areas.Reports.Controllers
{
    public class PerformanceController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Overview()
        {
            return View();
        }
        [HttpGet]
        public IActionResult VehicleUtilization()
        {
            return View();
        }
        [HttpGet]
        public IActionResult RoutePerformance()
        {
            return View();
        }
        [HttpGet]
        public IActionResult DriverPerformance()
        {
            return View();
        }
    }
}
