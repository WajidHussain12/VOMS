using Microsoft.AspNetCore.Mvc;

namespace VOMS.Web.Areas.Dashboard.Controllers
{
    public class MainDashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
