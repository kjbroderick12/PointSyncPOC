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
                    using var scope = _scopeFactory.CreateScope();

                    var syncService = scope.ServiceProvider
                        .GetRequiredService<AzureSyncService>();

                    var dbContext = scope.ServiceProvider
                        .GetRequiredService<ApplicationDbContext>();

                    var nowUtc = DateTime.UtcNow;

                    var nowPacific = TimeZoneInfo.ConvertTimeFromUtc(
                        nowUtc,
                        PacificTime);

                    var scheduledTime = nowPacific.Date.Add(RunTime);

                    var syncStatus = await dbContext.SyncStatus.FirstOrDefaultAsync();

                    if (syncStatus == null)
                    {
                        syncStatus = new SyncStatus
                        {
                            LastSyncTimeUtc = null
                        };

                        dbContext.SyncStatus.Add(syncStatus);
                        await dbContext.SaveChangesAsync(stoppingToken);
                    }

                    var lastRunDate = syncStatus.LastSyncTimeUtc?.Date;

                    // Run once per day after scheduled time
                    if (lastRunDate != nowPacific.Date &&
                        nowPacific >= scheduledTime)
                    {
                        _logger.LogInformation(
                            "Starting Azure DevOps sync at {Time}",
                            nowPacific);

                        await syncService.SyncAllUsersAsync();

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