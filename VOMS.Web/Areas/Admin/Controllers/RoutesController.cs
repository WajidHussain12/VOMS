using Microsoft.AspNetCore.Mvc;

namespace VOMS.Web.Areas.Admin.Controllers
{
    public class RoutesController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Edit()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Delete()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Details()
        {
            return View();
        }
    }
}
