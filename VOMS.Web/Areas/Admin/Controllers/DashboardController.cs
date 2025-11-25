using Microsoft.AspNetCore.Mvc;

namespace VOMS.Web.Areas.Admin.Controllers
{
    public class DashboardController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }
    }
}
