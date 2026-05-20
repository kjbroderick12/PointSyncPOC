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
            var userId = await _context.Users
                .Where(u => u.Email == userEmail)
                .Select(u => u.Id)
                .FirstOrDefaultAsync();

            if (userId == 0)
                return new List<WorkItemViewModel>();

            var (startUtc, endUtc) = DateRangeHelper.GetCurrentMonthUtc();

            return await _context.WorkItems
                .AsNoTracking()
                .Where(w =>
                    w.UserId == userId &&
                    w.DateCompleted.HasValue &&
                    w.DateCompleted >= startUtc &&
                    w.DateCompleted < endUtc)
                .OrderByDescending(w => w.DateCompleted)
                .Select(w => new WorkItemViewModel
                {
                    ABNumber = w.ABNumber,
                    Points = w.Points,
                    DateCompleted = w.DateCompleted,
                    IsManual = w.IsManual
                })
                .ToListAsync();
        }
    }
}