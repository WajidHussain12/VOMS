using Microsoft.AspNetCore.Mvc;

namespace VOMS.Web.Areas.Operations.Controllers
{
    public class LiveTrackingController : Controller
    {
        [HttpGet]
        public IActionResult Control()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Monitoring()
        {
            return View();
        }
    }
}
