using Microsoft.Extensions.Caching.Memory;
using MineSol.Backend.Dtos;
using MineSol.Backend.Entities;
using MineSol.Backend.Interfaces;
using MineSol.Backend.Uow;
using MineSol.Backend.Utils;
using System;

namespace MineSol.Backend.Services
{
    public class CurrentExpeditionCacheService : ICurrentExpeditionCacheService
    {
        private readonly IMemoryCache _memoryCache;
        private readonly IUow _uow;
        private readonly ISolanaGameReadService _solanaGameReadService;

        public CurrentExpeditionCacheService(
            IMemoryCache memoryCache,

            IUow uow,
            ISolanaGameReadService solanaGameReadService)
        {
            _memoryCache = memoryCache;
            _uow = uow;
            _solanaGameReadService = solanaGameReadService;
        }

        public async Task<int> GetCurrentExpeditionNumberAsync(CancellationToken cancellationToken = default)
        {
            if (_memoryCache.TryGetValue(CacheKeys.CurrentExpeditionNumber, out int expeditionNumber))
            {
                return expeditionNumber;
            }

            //using var scope = _scopeFactory.CreateScope();
            //var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var gameStateRepository = _uow.GetRepository<GameState>();
            var expeditionRespository = _uow.GetRepository<Expedition>();
            var gameState = (await gameStateRepository.GetAll()).FirstOrDefault();
            var expedition = await expeditionRespository.GetByFilter(x=>x.Id == gameState.CurrentExpeditionId);
            //expeditionNumber = await context.GameStates
            //    .Select(x => x.CurrentExpedition!.ExpeditionNumber)
            //    .FirstAsync(cancellationToken);

            _memoryCache.Set(
                CacheKeys.CurrentExpeditionNumber,
                expedition.ExpeditionNumber,
                TimeSpan.FromHours(24));
            //_memoryCache.TryGetValue(CacheKeys.CurrentExpeditionNumber, out expeditionNumber);
            return expedition.ExpeditionNumber;
        }

        public void SetCurrentExpeditionNumber(int expeditionNumber)
        {
            //await _solanaGameReadService.GetPreviousRoundAccountAsync();
            _memoryCache.Set(
                CacheKeys.CurrentExpeditionNumber,
                expeditionNumber,
                TimeSpan.FromHours(24));
        }

        public void RemoveCurrentExpeditionNumber()
        {
            _memoryCache.Remove(CacheKeys.CurrentExpeditionNumber);
        }
        public async Task<int> GetCurrentExpeditionIdAsync(CancellationToken cancellationToken = default)
        {
            if (_memoryCache.TryGetValue(CacheKeys.CurrentExpeditionId, out int expeditionId))
            {
                return expeditionId;
            }

            //using var scope = _scopeFactory.CreateScope();
            //var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var gameStateRepository = _uow.GetRepository<GameState>();

            var gameState = (await gameStateRepository.GetAll()).FirstOrDefault();
            //expeditionNumber = await context.GameStates
            //    .Select(x => x.CurrentExpedition!.ExpeditionNumber)
            //    .FirstAsync(cancellationToken);

            _memoryCache.Set(
                CacheKeys.CurrentExpeditionNumber,
                gameState.CurrentExpeditionId,
                TimeSpan.FromHours(24));
            //_memoryCache.TryGetValue(CacheKeys.CurrentExpeditionNumber, out expeditionNumber);
            return gameState.CurrentExpeditionId;
        }
        public PreviousRoundAccountDto GetPreviousShift(CancellationToken cancellationToken = default)
        {
            if (_memoryCache.TryGetValue(CacheKeys.PreviousShiftPdaData, out PreviousRoundAccountDto previousShiftPdaData) && previousShiftPdaData!=null)
            {
                return previousShiftPdaData;
            }
            return new PreviousRoundAccountDto();
        }
        public void SetPreviousShiftPda(PreviousRoundAccountDto previousShiftPdaData)
        {

            _memoryCache.Set(
                CacheKeys.PreviousShiftPdaData,
                previousShiftPdaData,
                TimeSpan.FromHours(24));
        }
        public void RemovePreviousShiftPdaData()
        {
            _memoryCache.Remove(CacheKeys.PreviousShiftPdaData);
        }
        public CurrentRoundAccountDto GetCurrentShift(CancellationToken cancellationToken = default)
        {
            if (_memoryCache.TryGetValue(CacheKeys.CurrentShiftPdaData, out CurrentRoundAccountDto? currentShiftPdaData) && currentShiftPdaData != null)
            {
                return currentShiftPdaData;
            }
            return new CurrentRoundAccountDto();
        }
    }
}
