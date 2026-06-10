using Microsoft.EntityFrameworkCore;
using PointSyncPOC.Data;
using PointSyncPOC.ViewModels;
using PointSyncPOC.Services;
using System.Globalization;

namespace PointSyncPOC.Services
{
    public class DashboardService
    {
        private readonly ApplicationDbContext _context;

        public DashboardService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardViewModel> GetDashboardAsync(
            string userEmail,
            int year,
            int month)
        {
            var userId = await _context.Users
                .Where(u => u.Email == userEmail)
                .Select(u => u.Id)
                .FirstOrDefaultAsync();

            if (userId == 0)
                return new DashboardViewModel();

            var (startUtc, endUtc) =
                DateRangeHelper.GetReportingMonthUtc(year, month);

            var currentDate = DateTime.UtcNow;

            var workItems = await _context.WorkItems
                .AsNoTracking()
                .Where(w =>
                    w.UserId == userId &&
                    w.DateCompleted.HasValue &&
                    (
                        (
                            w.IsManual &&
                            w.DateCompleted.Value.Month == month &&
                            w.DateCompleted.Value.Year == year
                        )
                        ||
                        (
                            !w.IsManual &&
                            w.DateCompleted >= startUtc &&
                            w.DateCompleted < endUtc
                        )
                    ))
                .OrderByDescending(w => w.DateCompleted)
                .Select(w => new WorkItemViewModel
                {
                    Id = w.Id,
                    ABNumber = w.ABNumber,
                    Points = w.Points,
                    DateCompleted = w.DateCompleted,
                    IsManual = w.IsManual,
                    CanEdit = w.IsManual &&
                          w.DateCompleted.HasValue &&
                          w.DateCompleted.Value.Month == currentDate.Month &&
                          w.DateCompleted.Value.Year == currentDate.Year
                })
                .ToListAsync();

            var syncStatus = await _context.SyncStatus
                .AsNoTracking()
                .FirstOrDefaultAsync();

            // Build available months (reporting-aware)
            var rawDates = await _context.WorkItems
                .AsNoTracking()
                .Where(w => w.UserId == userId && w.DateCompleted.HasValue)
                .Select(w => w.DateCompleted!.Value)
                .ToListAsync();

            var pacific = TimeZoneInfo.FindSystemTimeZoneById("Pacific Standard Time");

            var availableMonths = rawDates
                .Select(d =>
                {
                    var pacificTime = TimeZoneInfo.ConvertTimeFromUtc(d, pacific);
                    var adjusted = pacificTime.AddHours(-3);
                    return new { adjusted.Year, adjusted.Month };
                })
                .Distinct()
                .OrderByDescending(x => x.Year)
                .ThenByDescending(x => x.Month)
                .ToList();

            var viewModel = new DashboardViewModel
            {
                WorkItems = workItems,
                LastSyncTimeUtc = syncStatus?.LastSyncTimeUtc,
                SelectedMonth = month,
                SelectedYear = year,
                AvailableMonths = availableMonths
                    .Select(m => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
                    {
                        Value = $"{m.Month}-{m.Year}",
                        Text = $"{CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(m.Month)} {m.Year}"
                    })
                    .ToList()
            };

            return viewModel;
        }
    }
}