using Microsoft.AspNetCore.Mvc;

namespace PointSyncPOC.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
