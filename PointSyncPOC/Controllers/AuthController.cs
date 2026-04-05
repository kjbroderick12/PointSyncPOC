using Microsoft.AspNetCore.Mvc;

namespace PointSyncPOC.Controllers
{
    public class AuthController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
