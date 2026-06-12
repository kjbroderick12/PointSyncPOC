using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var workItem = await _workItemService.GetManualWorkItemForEditAsync(id);

            if (workItem == null)
            {
                return NotFound();
            }

            var now = DateTime.UtcNow;

            if (!workItem.DateCompleted.HasValue ||
            workItem.DateCompleted.Value.Month != now.Month ||
            workItem.DateCompleted.Value.Year != now.Year)
            {
                return Forbid();
            }

            var model = new EditWorkItemViewModel
            {
                Id = workItem.Id,
                Points = workItem.Points,
                ABNumber = workItem.ABNumber,
                DateCompleted = workItem.DateCompleted
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditWorkItemViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }


            var workItem = await _workItemService.GetManualWorkItemForEditAsync(model.Id);

            if(workItem == null)
            {
                return NotFound();
            }

            var now = DateTime.UtcNow;

            if (!workItem.DateCompleted.HasValue ||
            workItem.DateCompleted.Value.Month != now.Month ||
            workItem.DateCompleted.Value.Year != now.Year)
            {
                return Forbid();
            }

            workItem.ABNumber = model.ABNumber;
            workItem.Points = model.Points;
            workItem.DateCompleted = model.DateCompleted;

            await _workItemService.UpdateManualWorkItemAsync(workItem);

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var workItem = await _workItemService.GetManualWorkItemForEditAsync(id);

            if (workItem == null)
            {
                return NotFound();
            }

            var (startDate, endDate) = DateRangeHelper.GetCurrentMonthUtc();

            if (!workItem.DateCompleted.HasValue ||
                workItem.DateCompleted.Value < startDate ||
                workItem.DateCompleted.Value > endDate)
            {
                return RedirectToAction(nameof(Index));
            }

            await _workItemService.DeleteManualWorkItemAsync(id);

            return RedirectToAction(nameof(Index));
        }
    }
}