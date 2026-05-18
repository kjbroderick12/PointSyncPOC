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

        public async Task<List<WorkItemViewModel>> GetDashboardAsync(
            string userEmail)
        {
            var user = await _context.Users
                .Include(u => u.WorkItems)
                .FirstOrDefaultAsync(u => u.Email == userEmail);

            if (user == null)
            {
                return new List<WorkItemViewModel>();
            }

            var pacificZone = TimeZoneInfo.FindSystemTimeZoneById(
                "Pacific Standard Time");

            // TEMP hardcoded month for testing
            var startLocal = new DateTime(2026, 3, 1, 0, 0, 0);
            var endLocal = startLocal.AddMonths(1);

            var startUtc = TimeZoneInfo.ConvertTimeToUtc(
                startLocal,
                pacificZone);

            var endUtc = TimeZoneInfo.ConvertTimeToUtc(
                endLocal,
                pacificZone);

            return user.WorkItems
                .Where(w =>
                    w.DateCompleted.HasValue &&
                    w.DateCompleted >= startUtc &&
                    w.DateCompleted < endUtc)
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