using Microsoft.EntityFrameworkCore;
using PointSyncPOC.Data;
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
            var syncStatus = await GetOrCreateSyncStatusAsync();
            var lastSyncUtc = syncStatus.LastSyncTimeUtc;

            var users = await _context.Users
                .Select(u => u.Email)
                .ToListAsync();

            foreach (var email in users)
            {
                await SyncUserAsync(email, lastSyncUtc);
            }

            syncStatus.LastSyncTimeUtc = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }

        public async Task SyncUserAsync(string email, DateTime? lastSyncUtc)
        {
            if (string.IsNullOrWhiteSpace(email))
                return;

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == email);

            if (user == null)
                return;

            var azureItems = await _azure.GetCompletedWorkItemsAsync(email, lastSyncUtc);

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

            user.LastSyncTimeUtc = DateTime.UtcNow;

            await _context.SaveChangesAsync();
        }

        private async Task<SyncStatus> GetOrCreateSyncStatusAsync()
        {
            var status = await _context.Set<SyncStatus>()
                .FirstOrDefaultAsync();

            if (status != null)
                return status;

            status = new SyncStatus
            {
                LastSyncTimeUtc = null
            };

            _context.Set<SyncStatus>().Add(status);
            await _context.SaveChangesAsync();

            return status;
        }
    }
}