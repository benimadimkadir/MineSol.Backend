using MineSol.Backend.Entities;
using MineSol.Backend.Interfaces;
using MineSol.Backend.Interfaces.BackgroundServices;
using MineSol.Backend.Uow;

namespace MineSol.Backend.Services
{
    public class GameService : IGameService
    {
        private readonly IUow _uow;
        private readonly ISolanaGameReadService _solanaGameReadService;
        private readonly ICurrentExpeditionCacheService _cacheService;

        public GameService(IUow uow, ISolanaGameReadService solanaGameReadService, ICurrentExpeditionCacheService cacheService)
        {
            _uow = uow;
            _solanaGameReadService = solanaGameReadService;
            _cacheService = cacheService;
            //_solanaGameReadService = solanaGameReadService;
        }

        public async Task<long> CalculateUserMined(string publicKey)
        {
            //var currentRoundAccountDto =  await _solanaGameReadService.GetCurrentRoundAccountAsync();
            var expeditionRepository = _uow.GetRepository<Expedition>();
            var userExpeditionRepository = _uow.GetRepository<UserExpedition>();
            var unclaimedUserExpeditionList = await userExpeditionRepository.GetAllByFilter((x=> x.PublicKey==publicKey && x.SharedRewardLamports == 0),true);
            int totalFreeMined = 0;
            foreach (var unclaimedUSerExpedition in unclaimedUserExpeditionList) {
                var expedition = await expeditionRepository.GetByFilter((x=> x.Id == unclaimedUSerExpedition.ExpeditionId));
                if(expedition.SharedRewardPoolLamports == 0 || expedition.TotalSwings == 0)
                {
                    continue;
                }
                double userRewardRatio = 0;
                if (expedition.TotalSwings != 0)
                {
                    userRewardRatio = (double)unclaimedUSerExpedition.SwingCount / (double)expedition.TotalSwings;
                }
                //var userRewardRatio = (double)unclaimedUSerExpedition.SwingCount / (double)expedition.TotalSwings;
                double calculatedReward = userRewardRatio * (double)expedition.SharedRewardPoolLamports;
                if (calculatedReward <1 && calculatedReward >0) {
                    calculatedReward = 1;
                }
                //unclaimedUSerExpedition.SharedRewardLamports = (long)calculatedReward;
                UserExpedition newUnclaimedUserExpedition = new UserExpedition {
                    Id = unclaimedUSerExpedition.Id,
                    UserInfoId = unclaimedUSerExpedition.UserInfoId,
                    ExpeditionId = unclaimedUSerExpedition.ExpeditionId,
                    PublicKey = unclaimedUSerExpedition.PublicKey,
                    SwingCount = unclaimedUSerExpedition.SwingCount,
                    SharedRewardLamports = (long)calculatedReward,
                    IsWinner = unclaimedUSerExpedition.IsWinner,
                    ToolUpgradeAmount = unclaimedUSerExpedition.ToolUpgradeAmount,
                    CreatedAtUtc = unclaimedUSerExpedition.CreatedAtUtc,
                };
                totalFreeMined += (int)calculatedReward;
                userExpeditionRepository.Update(newUnclaimedUserExpedition, unclaimedUSerExpedition);
            }
            var userInfoRepository = _uow.GetRepository<UserInfo>();
            var userInfo = await userInfoRepository.GetByFilter((x => x.PublicKey == publicKey), true);
            if (totalFreeMined > 0)
            {

                userInfo.TotalFreeMined += (int)totalFreeMined;
                await _uow.SaveChangesAsync();
                return (int)totalFreeMined;
            }
            await _uow.SaveChangesAsync();

            return userInfo.TotalFreeMined;
        }
        public async Task<bool> CalculateEndedExpedition(int expeditionNumber)
        {
            var expeditionRepository = _uow.GetRepository<Expedition>();
            var endedExpedition = await expeditionRepository.GetByFilter((x => x.ExpeditionNumber == expeditionNumber), true);
            var endedExpeditionPdaData = await _solanaGameReadService.GetPreviousRoundAccountAsync();
            //var endedExpeditionPdaData = await _cacheService.SetPreviousShiftPda();
            _cacheService.SetPreviousShiftPda(endedExpeditionPdaData);
            endedExpedition.TotalTreasureLamports = (long)endedExpeditionPdaData.TotalCollectedLamports;
            endedExpedition.SharedRewardPoolLamports = (long)(endedExpeditionPdaData.TotalCollectedLamports * 0.4);
            endedExpedition.RandomnessRevealed = true;
            endedExpedition.RewardsDistributed = false;
            endedExpedition.WinnerPrizeLamports = (long)endedExpeditionPdaData.TotalCollectedLamports / 2;
            await _uow.SaveChangesAsync();
            return true;
        }
        public async Task<bool> CreateNewExpedition()
        {

            return true;
        }
    }
}
