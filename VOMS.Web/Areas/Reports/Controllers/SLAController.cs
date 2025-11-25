using Microsoft.AspNetCore.Mvc;

namespace VOMS.Web.Areas.Reports.Controllers
{
    public class SLAController : Controller
    {
        [HttpGet]
        public IActionResult Compliance()
        {
            return View();
        }
        [HttpGet]
        public IActionResult OnTimePerformance()
        {
            return View();
        }
        [HttpGet]
        public IActionResult DelayAnalysis()
        {
            return View();
        }
    }
}
