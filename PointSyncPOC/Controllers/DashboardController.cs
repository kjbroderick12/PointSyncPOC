using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PointSyncPOC.Data;
using PointSyncPOC.Models;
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
                DateCompleted = w.DateCompleted,
                IsManual = w.IsManual
            }).ToList() ?? new List<WorkItemViewModel>();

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

            var user = await _context.Users.FirstOrDefaultAsync();

            if (user == null)
            {
                return BadRequest("No user found.");
            }

            var workItem = new WorkItem
            {
                ABNumber = model.ABNumber,
                Points = model.Points,
                DateCompleted = model.DateCompleted ?? DateTime.Now,
                User = user,
                IsManual = true
            };

            _context.WorkItems.Add(workItem);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }
    }
}