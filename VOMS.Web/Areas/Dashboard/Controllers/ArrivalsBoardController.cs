using Microsoft.AspNetCore.Mvc;

namespace VOMS.Web.Areas.Dashboard.Controllers
{
    public class ArrivalsBoardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult HubSchedule()
        {
            return View();
        }
    }
}
