using Microsoft.EntityFrameworkCore;
using PointSyncPOC.Data;
using PointSyncPOC.DTOs;
using PointSyncPOC.Models;

namespace PointSyncPOC.Services
{
    public class AzureSyncService
    {
        private readonly ApplicationDbContext _context;
        private readonly AzureDevOpsService _azure;

        public AzureSyncService(ApplicationDbContext context, AzureDevOpsService azure)
        {
            _context = context;
            _azure = azure;
        }

        public async Task SyncAllUsersAsync()
        {
            var users = await _context.Users
                .Include(u => u.WorkItems)
                .ToListAsync();

            foreach (var user in users)
            {
                await SyncUserAsync(user);
            }

            await _context.SaveChangesAsync();
        }

        private async Task SyncUserAsync(User user)
        {
            if (string.IsNullOrWhiteSpace(user.Email))
                return;

            var azureItems = await GetAzureItemsForUserAsync(user.Email);

            var filteredItems = FilterItems(azureItems, user.Email);

            AddNewWorkItems(user, filteredItems);
        }

        private async Task<List<WorkItemDto>> GetAzureItemsForUserAsync(string email)
        {
            return await _azure.GetCompletedWorkItemsAsync(email);
        }

        private List<WorkItemDto> FilterItems(List<WorkItemDto> items, string email)
        {
            var pacificZone = TimeZoneInfo.FindSystemTimeZoneById("Pacific Standard Time");

            // Month start in PT
            var startLocal = new DateTime(DateTime.UtcNow.Year, 3, 1, 0, 0, 0);
            var endLocal = startLocal.AddMonths(1).AddHours(3);

            var startUtc = TimeZoneInfo.ConvertTimeToUtc(startLocal, pacificZone);
            var endUtc = TimeZoneInfo.ConvertTimeToUtc(endLocal, pacificZone);

            return items
                .Where(x =>
                    x.AssignedToEmail != null &&
                    x.AssignedToEmail.Equals(email, StringComparison.OrdinalIgnoreCase) &&
                    x.CompletedDate.HasValue &&
                    x.CompletedDate >= startUtc &&
                    x.CompletedDate < endUtc)
                .ToList();
        }

        private void AddNewWorkItems(User user, List<WorkItemDto> items)
        {
            foreach (var item in items)
            {
                var exists = user.WorkItems.Any(w =>
                    w.ABNumber == item.Id.ToString());

                if (exists)
                    continue;

                user.WorkItems.Add(new WorkItem
                {
                    ABNumber = item.Id.ToString(),
                    Points = item.StoryPoints ?? 0,
                    DateCompleted = item.CompletedDate ?? DateTime.UtcNow,
                    IsManual = false,
                    User = user
                });
            }
        }
    }
}
