using Microsoft.AspNetCore.Mvc;

namespace VOMS.Web.Areas.Admin.Controllers
{
    public class LocationsController : Controller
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
        public IActionResult Details()
        {
            return View();
        }


    }
}
