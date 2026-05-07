using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MineSol.Backend.Context;
using MineSol.Backend.Dtos;
using MineSol.Backend.Entities;
using MineSol.Backend.Interfaces;
using MineSol.Backend.Uow;
using MineSol.Backend.Utils;
using Solnet.Rpc;
using Microsoft.Extensions.Options;
using System.Threading;

namespace MineSol.Backend.Services
{
    public class UserService : IUserService
    {
        private readonly IUow _uow;
        private readonly ISolanaRpcService _solanaRpcService;
        private readonly IConfiguration _configuration;
        private readonly ISolanaGameReadService _solanaGameReadService;
        private readonly IGameService _gameService;
        private readonly ICurrentExpeditionCacheService _currentExpeditionCacheService;
        private readonly IReferralService _referralService;
        private readonly SolanaOptions _options;
        private readonly IRpcClient _rpcClient;
        //public async Task<bool> AddSwing(string publicKey, int swingAmount)
        //{
        //    var userExpeditionRepository = _uow.GetRepository<UserExpedition>();
        //    var userInfoRepository = _uow.GetRepository<UserInfo>();
        //    var gameStateRepository = _uow.GetRepository<GameState>();
        //    var expeditionRepository = _uow.GetRepository<Expedition>();

        //    var gameStateList = await gameStateRepository.GetAll();
        //    var gameState = gameStateList.FirstOrDefault();

        //    if (gameState == null)
        //    {
        //        return false;
        //    }

        //    var currentExpeditionId = gameState.CurrentExpeditionId;

        //    var userInfo = await userInfoRepository.GetByFilter(x => x.PublicKey == publicKey);
        //    if (userInfo == null)
        //    {
        //        userInfo = new UserInfo
        //        {
        //            PublicKey = publicKey,
        //            TotalFreeMined = 0,
        //            Swings = 0,
        //            Expedition = currentExpeditionId,
        //            ToolUpgradeAmount = 0,
        //            LastSwingTime = DateTime.UtcNow
        //        };

        //        await userInfoRepository.Create(userInfo);
        //    }

        //    var userExpedition = await userExpeditionRepository.GetByFilter(x =>
        //        x.ExpeditionId == currentExpeditionId &&
        //        x.PublicKey == publicKey);

        //    if (userExpedition == null)
        //    {
        //        userExpedition = new UserExpedition
        //        {
        //            PublicKey = publicKey,
        //            ExpeditionId = currentExpeditionId,
        //            SwingCount = 0,
        //            SharedRewardLamports = 0
        //        };

        //        await userExpeditionRepository.Create(userExpedition);
        //    }
        //    else
        //    {
        //        var elapsedSeconds = (DateTime.UtcNow - userInfo.LastSwingTime.Value).TotalSeconds;
        //        var maxAllowedSwings = (int)(elapsedSeconds * 3);
        //        if (swingAmount > maxAllowedSwings)
        //        {
        //            swingAmount = maxAllowedSwings;
        //        }
        //            userExpedition.SwingCount += swingAmount;
        //    }
        //    var expedition = await expeditionRepository.GetByFilter(x =>x.ExpeditionNumber == currentExpeditionId);
        //    if(expedition == null)
        //    {
        //        Expedition newExpedition = new Expedition {TotalSwings = swingAmount, ExpeditionNumber = currentExpeditionId};
        //        await expeditionRepository.Create(newExpedition);
        //    }
        //    else
        //    {
        //        var newExpedition = expedition;
        //        newExpedition.TotalSwings += swingAmount;
        //        expeditionRepository.Update(newExpedition,expedition);
        //    }
        //    userInfo.Swings += swingAmount;
        //    userInfo.Expedition = currentExpeditionId;
        //    userInfo.LastSwingTime = DateTime.UtcNow;

        //    await _uow.SaveChanges();
        //    return true;
        //}

        public UserService(IUow uow, ISolanaRpcService solanaRpcService, IConfiguration configuration, ISolanaGameReadService solanaGameReadService, IGameService gameService, ICurrentExpeditionCacheService currentExpeditionCacheService, IReferralService referralService, IOptions<SolanaOptions> options)
        {
            _uow = uow;
            _solanaRpcService = solanaRpcService;
            _configuration = configuration;
            _solanaGameReadService = solanaGameReadService;
            _gameService = gameService;
            _currentExpeditionCacheService = currentExpeditionCacheService;
            _referralService = referralService;
            _options = options.Value;
            _rpcClient = ClientFactory.GetClient(_options.RpcUrl);

        }

        public async Task<int> AddSwing(string publicKey, int swingAmount)
        {
            var swingsPerSecond = _configuration["Solana:SwingsPerSecond"];
            if (string.IsNullOrWhiteSpace(publicKey) || swingAmount <= 0)
            {
                return 0;
            }
            //var currentRoundPda = await _solanaGameReadService.GetCurrentRoundAccountAsync();
            var currentRoundPda = _currentExpeditionCacheService.GetCurrentShift();

            var userExpeditionRepository = _uow.GetRepository<UserExpedition>();
            var userInfoRepository = _uow.GetRepository<UserInfo>();
            //var gameStateRepository = _uow.GetRepository<GameState>();
            var expeditionRepository = _uow.GetRepository<Expedition>();
            //var gameState = (await gameStateRepository.GetAll()).FirstOrDefault();
            //if (gameState == null)
            //{
            //    return 0;
            //}

            //var currentExpeditionId = gameState.CurrentExpeditionId;
            var currentExpeditionId = await _currentExpeditionCacheService.GetCurrentExpeditionIdAsync();

            var userInfo = await userInfoRepository.GetByFilter(x => x.PublicKey == publicKey, true);
            if (userInfo == null)
            {
                userInfo = new UserInfo
                {
                    PublicKey = publicKey,
                    TotalFreeMined = 0,
                    Swings = 0,
                    Expedition = currentExpeditionId,
                    ToolUpgradeAmount = 0,
                    LastSwingTime = DateTime.UtcNow
                };

                await userInfoRepository.Create(userInfo);

                // New user should not instantly get arbitrary swings
                // unless you explicitly want that.
                //return await SaveAndReturnTrue();
                await SaveAndReturnTrue();
            }

            var lastSwingTime = userInfo.LastSwingTime ?? DateTime.UtcNow.AddSeconds(-10);
            var now = DateTime.UtcNow;
            var elapsedSeconds = (now - lastSwingTime).TotalSeconds;
            var maxAllowedSwings = (int)(elapsedSeconds * double.Parse(swingsPerSecond));

            if (maxAllowedSwings <= 0)
            {
                return 0;
            }

            if (swingAmount > maxAllowedSwings)
            {
                //return false;
                // or use:
                swingAmount = maxAllowedSwings;
            }

            var userExpedition = await userExpeditionRepository.GetByFilter(x =>
                x.ExpeditionId == currentExpeditionId &&
                x.PublicKey == publicKey, true);

            if (userExpedition == null)
            {
                userExpedition = new UserExpedition
                {
                    PublicKey = publicKey,
                    ExpeditionId = currentExpeditionId,
                    SwingCount = swingAmount,
                    SharedRewardLamports = 0,
                    UserInfoId = userInfo.Id
                };

                await userExpeditionRepository.Create(userExpedition);
            }
            else
            {
                if (userExpedition.ToolUpgradeAmount > 0)
                {
                    return userExpedition.SwingCount;
                }
                userExpedition.SwingCount += swingAmount;
            }

            //var expedition = await expeditionRepository.GetByFilter(x => x.Id == currentExpeditionId,true);
            //if (expedition == null)
            //{
            //    expedition = new Expedition
            //    {
            //        ExpeditionNumber = currentExpeditionId,
            //        TotalSwings = swingAmount
            //    };

            //    await expeditionRepository.Create(expedition);
            //    await _gameService.CalculateEndedExpedition((int)currentRoundPda.RoundId-1);
            //}
            //else
            //{
            //expedition.TotalSwings += swingAmount;
            //await _uow.ExecuteSqlInterpolatedAsync(
            // $"UPDATE Expeditions SET TotalSwings = TotalSwings + {swingAmount} WHERE Id = {currentExpeditionId}");
            await _uow.ExecuteSqlInterpolatedAsync(
                $@"UPDATE ""Expeditions""
                   SET ""TotalSwings"" = ""TotalSwings"" + {swingAmount}
                   WHERE ""Id"" = {currentExpeditionId}");
            //}


            userInfo.Swings += swingAmount;
            userInfo.Expedition = currentExpeditionId;
            userInfo.LastSwingTime = now;

            await _uow.SaveChangesAsync();
            return userExpedition.SwingCount;
        }

        private async Task<bool> SaveAndReturnTrue()
        {
            await _uow.SaveChangesAsync();
            return true;
        }

        //    public async Task<bool> UpgradeTool(string publicKey, int upgradeAmount,string signature)
        //    {
        //        //Wait confirmation
        //        //check user pda
        //        //check upgrade amount in pda
        //        //calculate swing amount
        //        //add swings
        //        //add swings to global
        //        var userExpeditionRepository = _uow.GetRepository<UserExpedition>();
        //        var userInfoRepository = _uow.GetRepository<UserInfo>();
        //        var gameStateRepository = _uow.GetRepository<GameState>();
        //        var expeditionRepository = _uow.GetRepository<Expedition>();
        //        var currentGameExpeditionList = await gameStateRepository.GetAll();
        //        var currentGameExpedition = currentGameExpeditionList[0];
        //        var userCurrentExpedition = await userExpeditionRepository.GetByFilter((x =>
        //                x.ExpeditionId == currentGameExpedition.CurrentExpeditionId && x.PublicKey == publicKey));
        //        var now = DateTime.UtcNow;

        //        // next midnight UTC
        //        var endOfDayUtc = now.Date.AddDays(1);

        //        // seconds remaining
        //        var secondsRemaining = (endOfDayUtc - now).TotalSeconds;


        //        var swingAmount = (int)Math.Floor(secondsRemaining) * 3;
        //        var userInfo = await userInfoRepository.GetByFilter((x => x.PublicKey == publicKey));
        //        if (userInfo == null)
        //        {
        //            userInfo = new UserInfo
        //            {
        //                PublicKey = publicKey,
        //                TotalFreeMined = 0,
        //                Swings = 0,
        //                Expedition = currentGameExpedition.CurrentExpeditionId ,
        //                ToolUpgradeAmount = 0,
        //                LastSwingTime = DateTime.UtcNow
        //            };

        //            await userInfoRepository.Create(userInfo);

        //            // New user should not instantly get arbitrary swings
        //            // unless you explicitly want that.
        //            return await SaveAndReturnTrue();
        //        }
        //        var newUserExpedition = userCurrentExpedition;
        //        //var currentExpedition = await expeditionRepository.GetByFilter((x => x.Id == currentGameExpedition.CurrentExpeditionId),true);
        //        if (userCurrentExpedition == null)
        //        {
        //            //var userInfo = await userInfoRepository.GetByFilter((x => x.PublicKey == publicKey));
        //            userCurrentExpedition = new UserExpedition {PublicKey = publicKey,ExpeditionId= currentGameExpedition.CurrentExpeditionId,ToolUpgradeAmount=upgradeAmount, UserInfoId = userInfo.Id,SwingCount=swingAmount };
        //            await userExpeditionRepository.Create(userCurrentExpedition);
        //            //var updatedExpedition = currentExpedition;
        //            //currentExpedition.TotalSwings += swingAmount;
        //            await _uow.ExecuteSqlInterpolatedAsync(
        //$"UPDATE Expeditions SET TotalSwings = TotalSwings + {swingAmount} WHERE Id = {currentGameExpedition.CurrentExpeditionId}");

        //            //expeditionRepository.Update(updatedExpedition,currentExpedition);
        //        }
        //        else
        //        {

        //            newUserExpedition.SwingCount += swingAmount;
        //            newUserExpedition.ToolUpgradeAmount = upgradeAmount;
        //            userExpeditionRepository.Update(newUserExpedition,userCurrentExpedition);
        //            //var updatedExpedition = currentExpedition;
        //            //currentExpedition.TotalSwings += swingAmount;
        //            await _uow.ExecuteSqlInterpolatedAsync(
        //$"UPDATE Expeditions SET TotalSwings = TotalSwings + {swingAmount} WHERE Id = {currentGameExpedition.CurrentExpeditionId}");

        //            //expeditionRepository.Update(updatedExpedition, currentExpedition);
        //        }
        //        try
        //        {
        //            await _uow.SaveChangesAsync();
        //        }
        //        catch (DbUpdateConcurrencyException)
        //        {
        //            //currentExpedition = await expeditionRepository.GetByFilter((x => x.Id == currentGameExpedition.CurrentExpeditionId), true);
        //            userExpeditionRepository.Update(newUserExpedition, userCurrentExpedition);
        //            //currentExpedition.TotalSwings += swingAmount;
        //            await _uow.ExecuteSqlInterpolatedAsync(
        //$"UPDATE Expeditions SET TotalSwings = TotalSwings + {swingAmount} WHERE Id = {currentGameExpedition.CurrentExpeditionId}");

        //            await _uow.SaveChangesAsync();
        //            return true;
        //        }
        //        return false;
        //    }
        public async Task<bool> UpgradeTool(string publicKey, int upgradeAmount, string signature)
        {
            //var transactionConfirmed = await _solanaRpcService.WaitForConfirmationAsync(signature);
            //if (!transactionConfirmed)
            //{
            //    return false;
            //}
            //VerifyBuyByUserEntryStateAsync(publicKey,(ulong)upgradeAmount,);
            var swingsPerSecond = _configuration["Solana:SwingsPerSecond"];

            var userExpeditionRepository = _uow.GetRepository<UserExpedition>();
            var userInfoRepository = _uow.GetRepository<UserInfo>();
            var gameStateRepository = _uow.GetRepository<GameState>();
            var expeditionRepository = _uow.GetRepository<Expedition>();
            var upgradeToolRepository = _uow.GetRepository<UpgradeTool>();

            //var currentGameExpedition = (await gameStateRepository.GetAll()).FirstOrDefault();
            //if (currentGameExpedition == null)
            //{
            //    return false;
            //}
            //var currentExpedition = await expeditionRepository.GetByFilter(x=>x.Id == currentGameExpedition.CurrentExpeditionId);
            var currentExpedition = _currentExpeditionCacheService.GetCurrentShift();
            var currentExpeditionId = await _currentExpeditionCacheService.GetCurrentExpeditionIdAsync();
            var currentExpeditionNumber = currentExpedition.RoundId;
            //await Task.Delay(20000);
            //var transactionStatus = await VerifyBuyByUserEntryStateAsync(publicKey, (ulong)upgradeAmount, (ulong)currentExpeditionNumber);
            //if (!transactionStatus)
            //{
            //    return false;
            //}

            var now = DateTime.UtcNow;
            var endOfDayUtc = now.Date.AddDays(1);
            var secondsRemaining = (endOfDayUtc - now).TotalSeconds;
            var swingAmount = (int)Math.Floor(secondsRemaining) * int.Parse(swingsPerSecond);

            if (swingAmount <= 0)
            {
                return false;
            }

            var latestBlockhash = await _rpcClient.GetLatestBlockHashAsync();
            if (!latestBlockhash.WasSuccessful || latestBlockhash.Result is null)
                throw new InvalidOperationException("Could not fetch recent blockhash.");

            string blockhash = latestBlockhash.Result.Value.Blockhash;
            ulong lastValidBlockHeight = latestBlockhash.Result.Value.LastValidBlockHeight;

            var userInfo = await userInfoRepository.GetByFilter(x => x.PublicKey == publicKey, true);
            if (userInfo == null)
            {
                userInfo = new UserInfo
                {
                    PublicKey = publicKey,
                    TotalFreeMined = 0,
                    Expedition = currentExpeditionId,
                    ToolUpgradeAmount = 0,
                    LastSwingTime = DateTime.UtcNow
                };

                await userInfoRepository.Create(userInfo);
                await _uow.SaveChangesAsync(); // to get userInfo.Id if needed
            }

            var userCurrentExpedition = await userExpeditionRepository.GetByFilter(x =>
                x.ExpeditionId == currentExpeditionId &&
                x.PublicKey == publicKey, true);

            if (userCurrentExpedition == null)
            {
                userCurrentExpedition = new UserExpedition
                {
                    PublicKey = publicKey,
                    ExpeditionId = currentExpeditionId,
                    UserInfoId = userInfo.Id,
                };

                await userExpeditionRepository.Create(userCurrentExpedition);
            }
            //else
            //{
            //    userCurrentExpedition.SwingCount += swingAmount;
            //    userCurrentExpedition.ToolUpgradeAmount = upgradeAmount;
            //}

            //userInfo.ToolUpgradeAmount = upgradeAmount;
            //userInfo.Swings += swingAmount;
            userInfo.Expedition = currentExpeditionId;
            userInfo.LastSwingTime = now;


            try
            {
                await _uow.SaveChangesAsync();

                //await _uow.ExecuteSqlInterpolatedAsync(
                //    $"UPDATE Expeditions SET TotalSwings = TotalSwings + {swingAmount} WHERE Id = {currentExpeditionId}");
                //await _referralService.ProcessReferralRewardAsync(publicKey,upgradeAmount,signature);
                //return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                return false;
            }
            UpgradeTool upgradeTool = new UpgradeTool
            {
                UpgradeAmount = upgradeAmount,
                SwingAmount = swingAmount,
                TransactionSignature = signature,
                UserExpeditionId = userCurrentExpedition.Id,
                UserInfoId = userInfo.Id,
                UpgradeDate = now,
                LastValidBlockHeight = (long)lastValidBlockHeight
            };
            await upgradeToolRepository.Create(upgradeTool);
            await _uow.SaveChangesAsync();
            return true;
        }
        public async Task<bool> VerifyBuyByUserEntryStateAsync(
    string userPublicKey,
    ulong expectedSteps,
    ulong expectedRoundNumber,
    CancellationToken cancellationToken = default)
        {
            var programId = _configuration["Solana:ProgramId"];

            string userEntryPda = UserEntryAccountParser.DeriveUserEntryPda(userPublicKey, programId);

            var accountInfo = await _solanaRpcService.GetAccountInfoAsync(userEntryPda, cancellationToken);
            if (accountInfo?.Result?.Value == null)
                return false;

            byte[] data = Convert.FromBase64String(accountInfo.Result.Value.Data[0]);

            var userEntry = UserEntryAccountParser.Parse(data);

            return userEntry.User == userPublicKey
                && userEntry.RoundId == expectedRoundNumber
                && userEntry.IncrementsBought == expectedSteps
                && userEntry.Claimed == false;
        }
        public async Task<UserInfo> CheckUser(string publicKey)
        {
            var userInfoRepository = _uow.GetRepository<UserInfo>();
            var userExpeditionRepository = _uow.GetRepository<UserExpedition>();
            //var appUserRespository = _uow.GetRepository<AppUser>();
            //await appUserRespository.GetByFilter();
            var userInfo = await userInfoRepository.GetByFilter(x => x.PublicKey == publicKey);
            if (userInfo == null)
            {
                var gameStateRepository = _uow.GetRepository<GameState>();
                var gameState = (await gameStateRepository.GetAll()).FirstOrDefault();
                UserInfo newUserInfo = new UserInfo { PublicKey = publicKey };
                await userInfoRepository.Create(newUserInfo);
                UserExpedition newUserExpedition = new() { PublicKey = publicKey, CreatedAtUtc = DateTime.UtcNow, ExpeditionId = gameState.CurrentExpeditionId, SharedRewardLamports = 0, SwingCount = 0, ToolUpgradeAmount = 0, UserInfo = newUserInfo };
                await userExpeditionRepository.Create(newUserExpedition);
                await _uow.SaveChangesAsync();
                return newUserInfo;
            }
            else
            {
                var totalMined = await _gameService.CalculateUserMined(publicKey);
                userInfo.TotalFreeMined = totalMined;
                return userInfo;
            }



        }
        public async Task<UserDataDto> GetUserData(string publicKey, CancellationToken cancellationToken)
        {
            var checkUser = await CheckUser(publicKey);
            var userPdaData = await _solanaGameReadService.GetUserEntryAccountAsync(publicKey, cancellationToken);
            var previousShiftPda = _currentExpeditionCacheService.GetPreviousShift(); //await _solanaGameReadService.GetPreviousRoundAccountAsync();
            var totalMined = await _gameService.CalculateUserMined(publicKey);
            var gameStateRepository = _uow.GetRepository<GameState>();
            var gameState = (await gameStateRepository.GetAll()).FirstOrDefault();
            var expeditionRepository = _uow.GetRepository<Expedition>();
            //var userExpaditionRepository = _uow.GetRepository<UserExpedition>();
            int currentSwings = 0;
            if (checkUser.Expedition == gameState.CurrentExpeditionId)
            {
                var userExpeditionRepository = _uow.GetRepository<UserExpedition>();
                var userExpedition = await userExpeditionRepository.GetByFilter(x => x.ExpeditionId == gameState.CurrentExpeditionId && x.PublicKey == publicKey);
                currentSwings = userExpedition.SwingCount; //checkUser.Swings;               
            }
            var isWinner = false;
            if (previousShiftPda.PrizeClaimed == false)
            {
                if (userPdaData.RoundId!=0 && userPdaData.RoundId == previousShiftPda.RoundId && userPdaData.StartRange <= previousShiftPda.WinningCounter && userPdaData.EndRange >= previousShiftPda.WinningCounter && !userPdaData.Claimed)
                {
                    isWinner = true;
                }
            }
            ulong userDataRent = 0;
            if (userPdaData.RoundId== 0)
            {
                var userDataPdaSize =long.Parse(_configuration["Solana:UserDataPdaSize"]);
                var requestResult = await _rpcClient.GetMinimumBalanceForRentExemptionAsync(userDataPdaSize);
                userDataRent = requestResult.Result;

            }


            //var userInfoRepository =  _uow.GetRepository<UserInfo>();
            //var userInfo = await userInfoRepository.GetByFilter(x=>x.PublicKey == publicKey);
            UserDataDto userDataDto = new UserDataDto { UserPda = userPdaData, UserTotalMined = checkUser.TotalFreeMined, UserTotalSwings = currentSwings, IsWinner = isWinner,UserDataRent=userDataRent };
            return userDataDto;

        }
        public async Task<bool> NewReferral(string referrer, string referral)
        {
            if (string.IsNullOrWhiteSpace(referrer) || string.IsNullOrWhiteSpace(referral))
            {
                return false;
            }

            referrer = referrer.Trim();
            referral = referral.Trim();

            if (referrer == referral)
            {
                return false;
            }

            var appUserRepository = _uow.GetRepository<AppUser>();

            var referrerUser = await appUserRepository.GetByFilter(x => x.PublicKey == referrer);
            if (referrerUser == null)
            {
                return false;
            }

            var referralUser = await appUserRepository.GetByFilter(x => x.PublicKey == referral);
            if (referralUser != null)
            {
                return false;
            }

            AppUser newAppUser = new AppUser
            {
                CreatedAtUtc = DateTime.UtcNow,
                PublicKey = referral,
                ReferredByUserId = referrerUser.Id
            };

            await appUserRepository.Create(newAppUser);
            await _uow.SaveChangesAsync();

            return true;
        }
        public async Task<UserReferralRewards> GetReferralRewards(string publicKey,int page,int pageSize)
        {
            if (publicKey == null)
                return new UserReferralRewards();
            var appUserRespository = _uow.GetRepository<AppUser>();
            var referralRewardEventRepository = _uow.GetRepository<ReferralRewardEvent>();
            var appUser = await appUserRespository.GetByFilter(x => x.PublicKey == publicKey);
            if(appUser == null)
            {
                return new UserReferralRewards();
            }

            //var referralRewardsList = await referralRewardEventRepository.GetAllByFilter(x => x.ReferrerUserId == appUser.Id);
            //var referralRewardsList = await referralRewardEventRepository
            //    .GetQuery()
            //    .Where(x => x.ReferrerUserId == appUser.Id)
            //    .Include(x => x.ReferredUser)
            //    .ToListAsync();
            var referralRewardsListPaged = await referralRewardEventRepository.GetPaged(
                pageNumber: page,
                pageSize: pageSize,
                filter: x => x.ReferrerUserId == appUser.Id,
                orderBy: q => q.OrderByDescending(x => x.Id),
                include: q => q.Include(x => x.ReferredUser)
            );
            var referralRewardsList = referralRewardsListPaged.Items;
            List<UserReferralHistory> userReferralHistoryList = new List<UserReferralHistory>();
            if (referralRewardsList != null)
            {
                foreach (var referralReward in referralRewardsList)
                {
                    var newUserReferralHistor = new UserReferralHistory
                    {
                        ReferredUserPublicKey = referralReward.ReferredUser.PublicKey,
                        RewardAmount = referralReward.RewardAmount,
                        DateTime = referralReward.CreatedAtUtc,

                    };
                    userReferralHistoryList.Add(newUserReferralHistor);
                }
            }
            var referralBalanceRepository = _uow.GetRepository<ReferralBalance>();
            var referralBalance = await referralBalanceRepository.GetByFilter(x=>x.UserId==appUser.Id);
            if (referralBalance == null)
                return new UserReferralRewards();
            UserReferralRewards newUserReferralRewards = new() { UserReferralHistories = userReferralHistoryList, TotalMined = referralBalance.ConfirmedAmount, TotalReferrals = referralBalance.TotalReferral, PageNumber= referralRewardsListPaged.PageNumber, PageSize= referralRewardsListPaged.PageSize, TotalCount= referralRewardsListPaged.TotalCount };
            return newUserReferralRewards;
        }
    }
}
