using Microsoft.Extensions.Caching.Memory;
using MineSol.Backend.Entities;
using MineSol.Backend.Interfaces.BackgroundServices;
using MineSol.Backend.Utils;

namespace MineSol.Backend.Services.BackgroundServices
{
    public class ExpeditionWatcherService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IMemoryCache _memoryCache;
        private readonly ILogger<ExpeditionWatcherService> _logger;

        public ExpeditionWatcherService(
            IServiceScopeFactory scopeFactory,
            IMemoryCache memoryCache,
            ILogger<ExpeditionWatcherService> logger)
        {
            _scopeFactory = scopeFactory;
            _memoryCache = memoryCache;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Expedition watcher started.");

            try
            {
                await RunRecoveryCheckAsync(stoppingToken);
            }
            catch (OperationCanceledException)
            {
                return;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during startup recovery check.");
            }

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var delay = GetDelayUntilNextUtcMidnight();
                    _logger.LogInformation("Sleeping until next UTC day end. Delay: {Delay}", delay);

                    await Task.Delay(delay, stoppingToken);

                    _logger.LogInformation("UTC day ended. Checking for new expedition start...");

                    await WaitForNewExpeditionAsync(stoppingToken);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error in expedition watcher.");
                    await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
                }
            }

            _logger.LogInformation("Expedition watcher stopped.");
        }

        private async Task RunRecoveryCheckAsync(CancellationToken stoppingToken)
        {
            using var scope = _scopeFactory.CreateScope();

            var syncService = scope.ServiceProvider.GetRequiredService<IExpeditionSyncService>();

            var result = await syncService.TryRecoveryExpeditionAsync(stoppingToken);

            if (result.NewExpeditionDetected)
            {
                var now = DateTime.UtcNow;
                _memoryCache.Set(CacheKeys.CurrentExpeditionNumber, result.ExpeditionNumber);
                _memoryCache.Set(CacheKeys.CurrentExpeditionDetectedAtUtc, now);
                _memoryCache.Set(CacheKeys.CurrentExpeditionId, result.ExpeditionId);
                if (result.PreviousShiftPdaData != null)
                {
                    _memoryCache.Set(CacheKeys.PreviousShiftPdaData, result.PreviousShiftPdaData);
                }
                _memoryCache.Set(CacheKeys.CurrentShiftPdaData, result.CurrentShiftPdaData);

                _logger.LogInformation(
                    "Recovery check detected current expedition. ExpeditionNumber={ExpeditionNumber}",
                    result.ExpeditionNumber);
            }
            else
            {
                _memoryCache.Set(CacheKeys.CurrentShiftPdaData, result.CurrentShiftPdaData);
                _memoryCache.Set(CacheKeys.PreviousShiftPdaData, result.PreviousShiftPdaData);
                _logger.LogInformation("Recovery check found no new expedition to sync.");
            }
        }

        private async Task WaitForNewExpeditionAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                using var scope = _scopeFactory.CreateScope();

                var syncService = scope.ServiceProvider.GetRequiredService<IExpeditionSyncService>();

                var result = await syncService.TrySyncNewExpeditionAsync(stoppingToken);

                if (result.NewExpeditionDetected)
                {
                    _memoryCache.Set(CacheKeys.CurrentExpeditionNumber, result.ExpeditionNumber);
                    _memoryCache.Set(CacheKeys.CurrentExpeditionDetectedAtUtc, DateTime.UtcNow);
                    _memoryCache.Set(CacheKeys.CurrentExpeditionId, result.ExpeditionId);
                    _memoryCache.Set(CacheKeys.PreviousShiftPdaData, result.PreviousShiftPdaData);
                    _memoryCache.Set(CacheKeys.CurrentShiftPdaData, result.CurrentShiftPdaData);

                    _logger.LogInformation(
                        "New expedition detected. ExpeditionNumber={ExpeditionNumber}",
                        result.ExpeditionNumber);

                    return;
                }

                _logger.LogInformation("New expedition not detected yet. Rechecking in 30 seconds.");
                _memoryCache.Set(CacheKeys.CurrentShiftPdaData, result.CurrentShiftPdaData);
                await Task.Delay(TimeSpan.FromSeconds(60), stoppingToken);
            }
        }

        private static TimeSpan GetDelayUntilNextUtcMidnight()
        {
            //For testting
            return TimeSpan.FromMinutes(1);
            //var now = DateTime.UtcNow;
            //var nextMidnight = now.Date.AddDays(1);
            //return nextMidnight - now;
        }
    }
}
