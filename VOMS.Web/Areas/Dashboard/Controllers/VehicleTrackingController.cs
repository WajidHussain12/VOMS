using Microsoft.AspNetCore.Mvc;

namespace VOMS.Web.Areas.Dashboard.Controllers
{
    public class VehicleTrackingController : Controller
    {
        public IActionResult Map()
        {
            return View();
        }
        public IActionResult Timeline()
        {
            return View();
        }
        public IActionResult Details()
        {
            return View();
        }
    }
}
