using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using PointSyncPOC.Services;
using PointSyncPOC.ViewModels;

namespace PointSyncPOC.Controllers
{
    public class DashboardController : Controller
    {
        private readonly DashboardService _dashboardService;
        private readonly WorkItemService _workItemService;

        public DashboardController(
            DashboardService dashboardService,
            WorkItemService workItemService)
        {
            _dashboardService = dashboardService;
            _workItemService = workItemService;
        }

        public async Task<IActionResult> Index()
        {
            var userEmail = HttpContext.Session.GetString("UserEmail");

            if (string.IsNullOrWhiteSpace(userEmail))
                return RedirectToAction("Login", "Account");

            var now = DateTime.UtcNow;

            var selectedMonth = now.Month;
            var selectedYear = now.Year;

            if (!string.IsNullOrEmpty(Request.Query["monthYear"]))
            {
                var parts = Request.Query["monthYear"].ToString().Split('-');

                selectedMonth = int.Parse(parts[0]);
                selectedYear = int.Parse(parts[1]);
            }

            var model = await _dashboardService.GetDashboardAsync(
                userEmail,
                selectedYear,
                selectedMonth);

            return View(model);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateWorkItemViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var userEmail = HttpContext.Session.GetString("UserEmail");

            if (string.IsNullOrWhiteSpace(userEmail))
                return RedirectToAction("Login", "Account");

            await _workItemService.CreateManualWorkItemAsync(userEmail, model);

            return RedirectToAction(nameof(Index));
        }
    }
}