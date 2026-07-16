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
            var user = await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Email == userEmail);

            if (user == null)
                return new DashboardViewModel();

            var userId = user.Id;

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

                    return new
                    {
                        adjusted.Year,
                        adjusted.Month
                    };
                })
                .Distinct()
                .ToList();

            // Always include the current reporting month
            var nowPacific = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, pacific);
            var adjustedNow = nowPacific.AddHours(-3);

            if (!availableMonths.Any(m =>
                m.Year == adjustedNow.Year &&
                m.Month == adjustedNow.Month))
            {
                availableMonths.Add(new
                {
                    Year = adjustedNow.Year,
                    Month = adjustedNow.Month
                });
            }

            availableMonths = availableMonths
                .OrderByDescending(x => x.Year)
                .ThenByDescending(x => x.Month)
                .ToList();

            var viewModel = new DashboardViewModel
            {
                WorkItems = workItems,
                LastSyncTimeUtc = user.LastSyncTimeUtc,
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