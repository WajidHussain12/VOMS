using Microsoft.AspNetCore.Mvc;

namespace VOMS.Web.Areas.Identity.Controllers
{
    public class ProfileController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Edit()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Notifications()
        {
            return View();
        }
    }
}
