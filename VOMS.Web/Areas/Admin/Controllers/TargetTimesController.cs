using Microsoft.AspNetCore.Mvc;

namespace VOMS.Web.Areas.Admin.Controllers
{
    public class TargetTimesController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Upload()
        {
            return View();
        }
        [HttpGet]
        public IActionResult BulkEdit()
        {
            return View();
        }
        [HttpGet]
        public IActionResult History()
        {
            return View();
        }
    }
}
