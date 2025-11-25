using Microsoft.AspNetCore.Mvc;

namespace VOMS.Web.Areas.Dashboard.Controllers
{
    public class AlarmsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Details()
        {
            return View();
        }
        public IActionResult Acknowledge()
        {
            return View();
        }
        public IActionResult History()
        {
            return View();
        }
    }
}
