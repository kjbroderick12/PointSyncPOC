using Microsoft.AspNetCore.Mvc;
using PointSyncPOC.Services;
using PointSyncPOC.ViewModels;
using Microsoft.AspNetCore.Http;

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
            {
                return RedirectToAction("Login", "Account");
            }

            var model = await _dashboardService.GetDashboardAsync(userEmail);

            return View(model);
        }

        // GET: Create
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateWorkItemViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var userEmail = HttpContext.Session.GetString("UserEmail");

            if (string.IsNullOrWhiteSpace(userEmail))
            {
                return RedirectToAction("Login", "Account");
            }

            await _workItemService.CreateManualWorkItemAsync(
                userEmail,
                model);

            return RedirectToAction(nameof(Index));
        }
    }
}