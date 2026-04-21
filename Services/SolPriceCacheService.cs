using Microsoft.Extensions.Caching.Memory;
using MineSol.Backend.Dtos;
using MineSol.Backend.Utils;

namespace MineSol.Backend.Services
{
    public interface ISolPriceCacheService
    {
        SolPriceCacheItem? Get();
        void Set(SolPriceCacheItem item);
    }

    public class SolPriceCacheService : ISolPriceCacheService
    {
        private readonly IMemoryCache _memoryCache;

        public SolPriceCacheService(IMemoryCache memoryCache)
        {
            _memoryCache = memoryCache;
        }

        public SolPriceCacheItem? Get()
        {
            _memoryCache.TryGetValue(CacheKeys.SolUsdcAvgPrice, out SolPriceCacheItem? item);
            return item;
        }

        public void Set(SolPriceCacheItem item)
        {
            _memoryCache.Set(
                CacheKeys.SolUsdcAvgPrice,
                item,
                TimeSpan.FromMinutes(2));
        }
    }
    }
