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
            var users = await _context.Users.ToListAsync();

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

            var azureItems = await _azure.GetCompletedWorkItemsAsync(user.Email);

            foreach (var item in azureItems)
            {
                if (!item.CompletedDate.HasValue)
                    continue;

                var abNumber = item.Id.ToString();

                var existing = await _context.WorkItems.FirstOrDefaultAsync(w =>
                    w.UserId == user.Id &&
                    w.ABNumber == abNumber);

                if (existing != null)
                    continue;

                _context.WorkItems.Add(new WorkItem
                {
                    UserId = user.Id,
                    ABNumber = abNumber,
                    Points = item.StoryPoints ?? 0,
                    DateCompleted = DateTime.SpecifyKind(item.CompletedDate.Value, DateTimeKind.Utc),
                    IsManual = false,
                    SourceTeam = string.Empty
                });
            }
        }
    }
}