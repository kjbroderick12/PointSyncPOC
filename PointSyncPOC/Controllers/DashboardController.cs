using Microsoft.AspNetCore.Mvc;
using PointSyncPOC.Services;

namespace PointSyncPOC.Controllers
{
    public class DashboardController : Controller
    {
        private readonly DashboardService _dashboardService;

        public DashboardController(DashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        public async Task<IActionResult> Index()
        {
            // TEMP until auth exists
            var userEmail = "test@email.com";

            var model = await _dashboardService.GetDashboardAsync(userEmail);

            return View(model);
        }
    }
}