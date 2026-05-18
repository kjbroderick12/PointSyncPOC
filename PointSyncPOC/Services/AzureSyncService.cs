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

        public AzureSyncService(
            ApplicationDbContext context,
            AzureDevOpsService azure)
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

            AddNewWorkItems(user, azureItems);
        }

        private async Task<List<WorkItemDto>> GetAzureItemsForUserAsync(string email)
        {
            return await _azure.GetCompletedWorkItemsAsync(email);
        }

        private void AddNewWorkItems(User user, List<WorkItemDto> items)
        {
            var filteredItems = items
                .Where(x =>
                    x.AssignedToEmail != null &&
                    x.AssignedToEmail.Equals(
                        user.Email,
                        StringComparison.OrdinalIgnoreCase))
                .ToList();

            foreach (var item in filteredItems)
            {
                var abNumber = item.Id.ToString();

                var exists = user.WorkItems
                    .Any(w => w.ABNumber == abNumber);

                if (exists)
                    continue;

                user.WorkItems.Add(new WorkItem
                {
                    ABNumber = abNumber,
                    Points = item.StoryPoints ?? 0,
                    DateCompleted = item.CompletedDate ?? DateTime.UtcNow,
                    IsManual = false,
                    User = user
                });
            }
        }
    }
}