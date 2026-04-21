namespace MineSol.Backend.Services.BackgroundServices
{
    public class SolPriceWorker : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<SolPriceWorker> _logger;

        public SolPriceWorker(
            IServiceScopeFactory scopeFactory,
            ILogger<SolPriceWorker> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("SOL price worker started.");

            await UpdatePriceAsync(stoppingToken);

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
                    await UpdatePriceAsync(stoppingToken);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to update SOL price cache.");
                }
            }

            _logger.LogInformation("SOL price worker stopped.");
        }

        private async Task UpdatePriceAsync(CancellationToken stoppingToken)
        {
            using var scope = _scopeFactory.CreateScope();

            var binancePriceService = scope.ServiceProvider.GetRequiredService<IBinancePriceService>();
            var cacheService = scope.ServiceProvider.GetRequiredService<ISolPriceCacheService>();

            var item = await binancePriceService.GetSolUsdcAvgPriceAsync(stoppingToken);
            cacheService.Set(item);

            _logger.LogInformation(
                "Updated SOLUSDC avg price cache. Price={Price}, CloseTime={CloseTime}",
                item.Price,
                item.CloseTime);
        }
    }
}
