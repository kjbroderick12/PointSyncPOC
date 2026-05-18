using Microsoft.AspNetCore.Mvc;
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
            // TEMP until auth exists. Replace with Azure DevOps email.
            var userEmail = "test@gmail.com";

            var model = await _dashboardService.GetDashboardAsync(userEmail);

            return View(model);
        }

        // GET: Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateWorkItemViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // TEMP until auth exists. Replace with Azure DevOps email. 
            var userEmail = "test@gmail.com";

            await _workItemService.CreateManualWorkItemAsync(
                userEmail,
                model);

            return RedirectToAction(nameof(Index));
        }
    }
}