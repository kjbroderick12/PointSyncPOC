using Microsoft.EntityFrameworkCore;
using PointSyncPOC.Data;
using PointSyncPOC.ViewModels;

namespace PointSyncPOC.Services
{
    public class DashboardService
    {
        private readonly ApplicationDbContext _context;

        public DashboardService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<WorkItemViewModel>> GetDashboardAsync(string userEmail)
        {
            var user = await _context.Users
                .Include(u => u.WorkItems)
                .FirstOrDefaultAsync(u => u.Email == userEmail);

            if (user == null)
                return new List<WorkItemViewModel>();

            return user.WorkItems
                .Where(w => w.DateCompleted.HasValue)
                .Select(w => new WorkItemViewModel
                {
                    ABNumber = w.ABNumber,
                    Points = w.Points,
                    DateCompleted = w.DateCompleted,
                    IsManual = w.IsManual
                })
                .OrderByDescending(w => w.DateCompleted)
                .ToList();
        }
    }
}