using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using PointSyncPOC.Data;
using PointSyncPOC.Models;

namespace PointSyncPOC.Services
{
    public class AzureSyncBackgroundService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<AzureSyncBackgroundService> _logger;

        private DateTime? _lastRunDate;

        private static readonly TimeZoneInfo PacificTime =
            TimeZoneInfo.FindSystemTimeZoneById("Pacific Standard Time");

        // 3:00 AM Pacific Time
        private static readonly TimeSpan RunTime = new TimeSpan(3, 0, 0);

        public AzureSyncBackgroundService(
            IServiceScopeFactory scopeFactory,
            ILogger<AzureSyncBackgroundService> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Azure Sync Background Service started.");

            using var timer = new PeriodicTimer(TimeSpan.FromMinutes(1));

            while (await timer.WaitForNextTickAsync(stoppingToken))
            {
                try
                {
                    var nowUtc = DateTime.UtcNow;

                    var nowPacific = TimeZoneInfo.ConvertTimeFromUtc(
                        nowUtc,
                        PacificTime);

                    var scheduledTime = nowPacific.Date.Add(RunTime);

                    // Run once per day after scheduled time
                    if (_lastRunDate != nowPacific.Date &&
                        nowPacific >= scheduledTime)
                    {
                        _logger.LogInformation(
                            "Starting Azure DevOps sync at {Time}",
                            nowPacific);

                        using var scope = _scopeFactory.CreateScope();

                        var syncService = scope.ServiceProvider
                            .GetRequiredService<AzureSyncService>();

                        var dbContext = scope.ServiceProvider
                            .GetRequiredService<ApplicationDbContext>();

                        // Run sync
                        await syncService.SyncAllUsersAsync();

                        // Update sync status
                        var syncStatus = await dbContext.SyncStatus
                            .FirstOrDefaultAsync();

                        if (syncStatus == null)
                        {
                            syncStatus = new SyncStatus();

                            dbContext.SyncStatus.Add(syncStatus);
                        }

                        syncStatus.LastSyncTimeUtc = DateTime.UtcNow;

                        await dbContext.SaveChangesAsync();

                        _lastRunDate = nowPacific.Date;

                        _logger.LogInformation(
                            "Azure DevOps sync completed at {Time}",
                            nowPacific);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(
                        ex,
                        "Error occurred during Azure DevOps sync.");
                }
            }
        }
    }
}