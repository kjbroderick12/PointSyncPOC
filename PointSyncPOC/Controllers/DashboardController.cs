using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PointSyncPOC.Data;
using PointSyncPOC.ViewModels;

namespace PointSyncPOC.Controllers
{
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // TEMP: grab first user (replace later with session/auth)
            var user = await _context.Users
                .Include(u => u.WorkItems)
                .FirstOrDefaultAsync();

            var model = user?.WorkItems.Select(w => new WorkItemViewModel
            {
                ABNumber = w.ABNumber,
                Points = w.Points,
                DateCompleted = w.DateCompleted
            }).ToList() ?? new List<WorkItemViewModel>();

            return View(model);
        }
    }
}