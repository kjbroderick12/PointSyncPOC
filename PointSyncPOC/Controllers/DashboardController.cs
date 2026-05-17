using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PointSyncPOC.Data;
using PointSyncPOC.Models;
using PointSyncPOC.Services;
using PointSyncPOC.ViewModels;

namespace PointSyncPOC.Controllers
{
    public class DashboardController : Controller
    {
        private readonly DashboardService _dashboardService;
        private readonly ApplicationDbContext _context;

        public DashboardController(
            DashboardService dashboardService,
            ApplicationDbContext context)
        {
            _dashboardService = dashboardService;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // TEMP until auth exists
            var userEmail = "kjbroderick12@gmail.com";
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

            // TEMP until auth exists
            var userEmail = "kjbroderick12@gmail.com";

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == userEmail);

            // Auto-create user for POC
            if (user == null)
            {
                user = new User
                {
                    Email = userEmail
                };

                _context.Users.Add(user);

                await _context.SaveChangesAsync();
            }

            var workItem = new WorkItem
            {
                ABNumber = model.ABNumber,
                Points = model.Points,
                DateCompleted = model.DateCompleted ?? DateTime.UtcNow,
                User = user,
                IsManual = true
            };

            _context.WorkItems.Add(workItem);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}