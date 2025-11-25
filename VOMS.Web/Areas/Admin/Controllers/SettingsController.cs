using Microsoft.AspNetCore.Mvc;

namespace VOMS.Web.Areas.Admin.Controllers
{
    public class SettingsController : Controller
    {
        [HttpGet]
        public IActionResult Alarms()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Notifications()
        {
            return View();
        }
        [HttpGet]
        public IActionResult General()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Integration()
        {
            return View();
        }

    }
}
