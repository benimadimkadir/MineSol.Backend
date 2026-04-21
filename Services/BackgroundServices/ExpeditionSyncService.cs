using MineSol.Backend.Dtos;
using MineSol.Backend.Entities;
using MineSol.Backend.Interfaces;
using MineSol.Backend.Interfaces.BackgroundServices;
using MineSol.Backend.Uow;
using System;
using System.Threading;

namespace MineSol.Backend.Services.BackgroundServices
{
    public class ExpeditionSyncService : IExpeditionSyncService
    {
        private readonly IUow _uow;
        private readonly ISolanaGameReadService _solanaGameReadService;
        private readonly IGameService _gameService;

        public ExpeditionSyncService(
            ISolanaGameReadService solanaGameReadService,
            IUow uow,
            IGameService gameService)
        {
            _solanaGameReadService = solanaGameReadService;
            _uow = uow;
            _gameService = gameService;
        }

        public async Task<ExpeditionSyncResult> TryRecoveryExpeditionAsync(CancellationToken cancellationToken = default)
        {
            var currentRoundDto = await _solanaGameReadService
            .GetCurrentRoundAccountAsync(cancellationToken);

            int chainExpeditionNumber = (int)currentRoundDto.RoundId;

            //int? dbCurrentExpeditionNumber = await _context.GameStates
            //    .Select(x => (int?)x.CurrentExpedition!.ExpeditionNumber)
            //    .FirstOrDefaultAsync(cancellationToken);
            var gameStateRespository = _uow.GetRepository<GameState>();
            var expeditionRepository = _uow.GetRepository<Expedition>();

            var gameState = (await gameStateRespository.GetAll()).SingleOrDefault();
            var dbCurrentExpedition = await expeditionRepository.GetByFilter(x => x.Id == gameState.CurrentExpeditionId, true);
            var currentShiftPdaData = await _solanaGameReadService.GetCurrentRoundAccountAsync();
            var previousShiftPdaData = await _solanaGameReadService.GetPreviousRoundAccountAsync();

            if (dbCurrentExpedition.ExpeditionNumber == chainExpeditionNumber)
            {
                return new ExpeditionSyncResult
                {
                    NewExpeditionDetected = false,
                    ExpeditionNumber = chainExpeditionNumber,
                    ExpeditionId = dbCurrentExpedition.Id,
                    PreviousShiftPdaData = previousShiftPdaData,
                    CurrentShiftPdaData = currentShiftPdaData
                };
            }

            //var expedition = await _context.Expeditions
            //    .FirstOrDefaultAsync(x => x.ExpeditionNumber == chainExpeditionNumber, cancellationToken);
            dbCurrentExpedition.EndedAtUtc = DateTime.UtcNow;
            dbCurrentExpedition.RandomnessRevealed = true;

            var expedition = await expeditionRepository.GetByFilter(x => x.ExpeditionNumber == chainExpeditionNumber);
            if (expedition == null)
            {
                expedition = new Expedition
                {
                    ExpeditionNumber = chainExpeditionNumber
                };
                await expeditionRepository.Create(expedition);
                await _gameService.CalculateEndedExpedition(dbCurrentExpedition.ExpeditionNumber);
                await _uow.SaveChangesAsync();
                //_context.Expeditions.Add(expedition);
                //await _context.SaveChangesAsync(cancellationToken);
                //await _uow.SaveChangesAsync();
                //await _gameService.CalculateEndedExpedition(chainExpeditionNumber-1);
            }

            //var gameState = await _context.GameStates.FirstAsync(cancellationToken);
            var trackedGameState = await gameStateRespository.GetByFilter(x => x.Id == gameState.Id, true);
            //GameState updatedGameState = new GameState { Id = gameState.Id, CurrentExpeditionId = expedition.Id };// gameState.CurrentExpeditionId = chainExpeditionNumber;
            //gameStateRespository.Update(updatedGameState,gameState);
            trackedGameState.CurrentExpeditionId = expedition.Id;
            //gameState.CurrentExpeditionId = expedition.Id;
            
            currentShiftPdaData = await _solanaGameReadService.GetCurrentRoundAccountAsync();
            //await _context.SaveChangesAsync(cancellationToken);
            await _uow.SaveChangesAsync();
            return new ExpeditionSyncResult
            {
                NewExpeditionDetected = true,
                ExpeditionNumber = chainExpeditionNumber,
                ExpeditionId = expedition.Id,
                PreviousShiftPdaData = previousShiftPdaData,
                CurrentShiftPdaData = currentShiftPdaData
            };
        }

        public async Task<ExpeditionSyncResult> TrySyncNewExpeditionAsync(CancellationToken cancellationToken = default)
        {
            
            var currentRoundDto = await _solanaGameReadService
                .GetCurrentRoundAccountAsync(cancellationToken);

            int chainExpeditionNumber = (int)currentRoundDto.RoundId;

            //int? dbCurrentExpeditionNumber = await _context.GameStates
            //    .Select(x => (int?)x.CurrentExpedition!.ExpeditionNumber)
            //    .FirstOrDefaultAsync(cancellationToken);
            var gameStateRespository = _uow.GetRepository<GameState>();
            var expeditionRepository = _uow.GetRepository<Expedition>();

            var gameState =  (await gameStateRespository.GetAll()).SingleOrDefault();
            var dbCurrentExpedition = await expeditionRepository.GetByFilter(x=>x.Id == gameState.CurrentExpeditionId,true);
            var currentShiftPdaData = await _solanaGameReadService.GetCurrentRoundAccountAsync();
            //var previousShiftPdaData = await _solanaGameReadService.GetPreviousRoundAccountAsync();


            if (dbCurrentExpedition.ExpeditionNumber == chainExpeditionNumber)
            {
                return new ExpeditionSyncResult
                {
                    NewExpeditionDetected = false,
                    ExpeditionNumber = chainExpeditionNumber,
                    ExpeditionId = dbCurrentExpedition.Id,
                    PreviousShiftPdaData = null,
                    CurrentShiftPdaData = currentShiftPdaData
                };
            }

            //var expedition = await _context.Expeditions
            //    .FirstOrDefaultAsync(x => x.ExpeditionNumber == chainExpeditionNumber, cancellationToken);
            dbCurrentExpedition.EndedAtUtc= DateTime.UtcNow;
            dbCurrentExpedition.RandomnessRevealed = true;

            var expedition = await expeditionRepository.GetByFilter(x=>x.ExpeditionNumber == chainExpeditionNumber);
            if (expedition == null)
            {
                expedition = new Expedition
                {
                    ExpeditionNumber = chainExpeditionNumber
                };
                await expeditionRepository.Create(expedition);
                await _gameService.CalculateEndedExpedition(dbCurrentExpedition.ExpeditionNumber);
                await _uow.SaveChangesAsync();
                //_context.Expeditions.Add(expedition);
                //await _context.SaveChangesAsync(cancellationToken);
                //await _uow.SaveChangesAsync();
                //await _gameService.CalculateEndedExpedition(chainExpeditionNumber-1);
            }

            //var gameState = await _context.GameStates.FirstAsync(cancellationToken);
            var trackedGameState = await gameStateRespository.GetByFilter(x=>x.Id == gameState.Id,true);
            //GameState updatedGameState = new GameState { Id = gameState.Id, CurrentExpeditionId = expedition.Id };// gameState.CurrentExpeditionId = chainExpeditionNumber;
            //gameStateRespository.Update(updatedGameState,gameState);
            trackedGameState.CurrentExpeditionId = expedition.Id;
            //gameState.CurrentExpeditionId = expedition.Id;
            var previousShiftPdaData = await _solanaGameReadService.GetPreviousRoundAccountAsync();
            currentShiftPdaData = await _solanaGameReadService.GetCurrentRoundAccountAsync();
            //await _context.SaveChangesAsync(cancellationToken);
            await _uow.SaveChangesAsync();
            return new ExpeditionSyncResult
            {
                NewExpeditionDetected = true,
                ExpeditionNumber = chainExpeditionNumber,
                ExpeditionId = expedition.Id,
                PreviousShiftPdaData = previousShiftPdaData,
                CurrentShiftPdaData = currentShiftPdaData
            };
        }
    }
}
