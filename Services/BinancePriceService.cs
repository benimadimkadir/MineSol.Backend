using MineSol.Backend.Dtos;
using System.Globalization;

namespace MineSol.Backend.Services
{
    public interface IBinancePriceService
    {
        Task<SolPriceCacheItem> GetSolUsdcAvgPriceAsync(CancellationToken cancellationToken = default);
    }

    public class BinancePriceService : IBinancePriceService
    {
        private readonly HttpClient _httpClient;

        public BinancePriceService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<SolPriceCacheItem> GetSolUsdcAvgPriceAsync(CancellationToken cancellationToken = default)
        {
            var response = await _httpClient.GetFromJsonAsync<BinanceAvgPriceResponse>(
                "/api/v3/avgPrice?symbol=SOLUSDC",
                cancellationToken);

            if (response == null)
            {
                throw new InvalidOperationException("Binance returned an empty response.");
            }

            if (!decimal.TryParse(response.Price, NumberStyles.Any, CultureInfo.InvariantCulture, out var price))
            {
                throw new InvalidOperationException($"Could not parse Binance price '{response.Price}'.");
            }

            return new SolPriceCacheItem
            {
                Price = price,
                Mins = response.Mins,
                CloseTime = response.CloseTime,
                FetchedAtUtc = DateTime.UtcNow
            };
        }
    }
}
