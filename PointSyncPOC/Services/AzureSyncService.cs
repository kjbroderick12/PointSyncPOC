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
                .Select(u => u.Email)
                .ToListAsync();

            foreach (var email in users)
            {
                await SyncUserAsync(email);
            }
        }

        public async Task SyncUserAsync(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return;

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == email);

            if (user == null)
                return;

            var azureItems = await _azure.GetCompletedWorkItemsAsync(email);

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

            await _context.SaveChangesAsync();
        }
    }
}