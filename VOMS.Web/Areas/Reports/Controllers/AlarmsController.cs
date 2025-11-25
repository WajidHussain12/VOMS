using Microsoft.AspNetCore.Mvc;

namespace VOMS.Web.Areas.Reports.Controllers
{
    public class AlarmsController : Controller
    {
        [HttpGet]
        public IActionResult Summary()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Trends()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Resolution()
        {
            return View();
        }
    }
}
