using MineSol.Backend.Entities;
using MineSol.Backend.Interfaces;
using MineSol.Backend.Uow;

namespace MineSol.Backend.Services
{
    public class ReferralService : IReferralService
    {
        private readonly IUow _uow;
        private readonly IConfiguration _configuration;

        public ReferralService(IUow uow, IConfiguration configuration)
        {
            _uow = uow;
            _configuration = configuration;
        }
        public async Task<bool> NewReferral(string referrer, string referral)
        {
            if (string.IsNullOrWhiteSpace(referrer) || string.IsNullOrWhiteSpace(referral) || referrer == referral)
            {
                return false;
            }
            var appUserRepository = _uow.GetRepository<AppUser>();
            var referrerUser = await appUserRepository.GetByFilter((x=> x.PublicKey == referrer));
            int referrerId;
            if(referrerUser == null)
            {
                AppUser newReferrerAppUser = new AppUser {CreatedAtUtc = DateTime.UtcNow,PublicKey=referrer };
                await appUserRepository.Create(newReferrerAppUser);
                await _uow.SaveChangesAsync();
                referrerId = newReferrerAppUser.Id;
            }
            else
            {
                referrerId = referrerUser.Id;
            }
                var referralUser = await appUserRepository.GetByFilter((x => x.PublicKey == referral));
            if (referralUser != null) { return false; }
            AppUser newAppUser = new AppUser { CreatedAtUtc = DateTime.UtcNow, PublicKey = referral, ReferredByUserId = referrerId };

            await appUserRepository.Create(newAppUser);
            var referralBalanceRespository = _uow.GetRepository<ReferralBalance>();
            var referralBalance = await referralBalanceRespository.GetByFilter(x=>x.UserId == referrerId,true);
            if(referralBalance == null)
            {
                ReferralBalance newReferralBalance = new()
                {
                    UserId = referrerId,
                    TotalReferral = 1,
                    UpdatedAtUtc = DateTime.UtcNow,

                };
                await referralBalanceRespository.Create(newReferralBalance);
            }
            else
            {
                referralBalance.TotalReferral += 1;
            }
                await _uow.SaveChangesAsync();


            return true;
        }

        //public async Task ProcessReferralRewardAsync(string userPublicKey, int amount, string sourceReference)
        //{
        //    var appUserRepository = _uow.GetRepository<AppUser>();
        //    var userAppUser = await appUserRepository.GetByFilter(x => x.PublicKey == userPublicKey);
        //    if (userAppUser == null)
        //    { return; }
        //        var referralRewardEventsRepository = _uow.GetRepository<ReferralRewardEvent>();
        //    var referralEvent = await referralRewardEventsRepository.GetByFilter(x=>x.ReferredUserId == userAppUser.Id,true);
        //    if(referralEvent == null || referralEvent.Status == Enums.Referrals.ReferralRewardStatus.Confirmed)
        //    {
        //        return;
        //    }
        //    var referralTriggerAmountConfiguration = _configuration["Solana:ReferralTriggerAmount"];


        //        var referrer = userAppUser.ReferredByUser;
        //        if (referrer != null) {
        //            var userInfoRepository = _uow.GetRepository<UserInfo>();
        //            var userInfo = await userInfoRepository.GetByFilter(x => x.PublicKey == userPublicKey,true);
        //            if (referralTriggerAmountConfiguration == null) { return; }
        //            var referralTriggerAmount = int.Parse(referralTriggerAmountConfiguration);
        //            if (userInfo.Swings > referralTriggerAmount)
        //            {
        //                var referralRewardAmount = _configuration["Solana:ReferralRewardAmount"];
        //                userInfo.Swings += int.Parse(referralRewardAmount);
        //                referralEvent.ConfirmedAtUtc = DateTime.UtcNow;
        //                referralEvent.RewardAmount = int.Parse(referralRewardAmount);
        //                referralEvent.Status = Enums.Referrals.ReferralRewardStatus.Confirmed;
        //                await _uow.SaveChangesAsync();

        //    }
        //        }
        //    return;

        //}
        public async Task ProcessReferralRewardAsync(string userPublicKey,int upgradeAmount, string signature)
        {
            if (string.IsNullOrWhiteSpace(userPublicKey))
            {
                return;
            }

            var appUserRepository = _uow.GetRepository<AppUser>();
            var userAppUser = await appUserRepository.GetByFilter(x => x.PublicKey == userPublicKey);

            if (userAppUser == null || userAppUser.ReferredByUserId == null)
            {
                return;
            }
            int referrerUserId = userAppUser.ReferredByUserId.Value;
            var userInfoRepository = _uow.GetRepository<UserInfo>();

            var referredUserInfo = await userInfoRepository.GetByFilter(x => x.PublicKey == userPublicKey, true);
            if (referredUserInfo == null)
            {
                return;
            }
            var referralRewardEventsRepository = _uow.GetRepository<ReferralRewardEvent>();
            //var referralEvent = await referralRewardEventsRepository.GetByFilter(
            //    x => x.ReferredUserId == userAppUser.Id,
            //    true);

             var upgradeCostLamport = _configuration["Solana:UpgradeCostLamport"];
            var referralBonusPercentage = _configuration["Solana:ReferralBonusPercentage"];
            var referrerUser = await appUserRepository.GetByFilter(x => x.Id == userAppUser.ReferredByUserId.Value);
            var referrerUserInfo = await userInfoRepository.GetByFilter(x=>x.PublicKey == referrerUser.PublicKey,true);

            ReferralRewardEvent newReferralRewadEvent = new ReferralRewardEvent
            {
                Source = Enums.Referrals.ReferralRewardSource.SolPurchase,
                ReferredUserId = userAppUser.Id,
                ReferrerUserId = userAppUser.ReferredByUserId.Value,
                TriggerAmount =(ulong)(upgradeAmount * int.Parse(upgradeCostLamport)),
                RewardAmount = (ulong)(upgradeAmount * int.Parse(upgradeCostLamport)* int.Parse(referralBonusPercentage) / 100),
                CreatedAtUtc = DateTime.UtcNow,
                SourceReference = signature,
                Status = Enums.Referrals.ReferralRewardStatus.Paid,


            };
            await referralRewardEventsRepository.Create(newReferralRewadEvent);
            referrerUserInfo.TotalFreeMined += (int)newReferralRewadEvent.RewardAmount;
            var referralBalanceRepository = _uow.GetRepository<ReferralBalance>();
            var referralBalance = await  referralBalanceRepository.GetByFilter(x=>x.UserId == userAppUser.ReferredByUserId,true);
            if (referralBalance == null)
            {
                ReferralBalance newReferralBalance = new()
                {
                    UserId = referrerUserId,
                    ConfirmedAmount = (ulong)(upgradeAmount * int.Parse(upgradeCostLamport) * int.Parse(referralBonusPercentage) / 100),
                    TotalReferral = 1,
                };
                await referralBalanceRepository.Create(newReferralBalance);
            }
            else
            {
                referralBalance.ConfirmedAmount += (ulong)(upgradeAmount * int.Parse(upgradeCostLamport) * int.Parse(referralBonusPercentage) / 100);
            }


                //if (referralEvent.Status == Enums.Referrals.ReferralRewardStatus.Confirmed)
                //{
                //    return;
                //}

                //var referralTriggerAmountConfiguration = _configuration["Solana:ReferralTriggerAmount"];
                //var referralRewardAmountConfiguration = _configuration["Solana:ReferralRewardAmount"];

                //if (!int.TryParse(referralTriggerAmountConfiguration, out var referralTriggerAmount))
                //{
                //    return;
                //}

                //if (!int.TryParse(referralRewardAmountConfiguration, out var referralRewardAmount))
                //{
                //    return;
                //}



                //if (referredUserInfo.Swings < referralTriggerAmount)
                //{
                //    return;
                //}

                //var referrerUser = await appUserRepository.GetByFilter(x => x.Id == userAppUser.ReferredByUserId.Value);
                //if (referrerUser == null)
                //{
                //    return;
                //}

                //var referrerUserInfo = await userInfoRepository.GetByFilter(x => x.PublicKey == referrerUser.PublicKey, true);
                //if (referrerUserInfo == null)
                //{
                //    return;
                //}

                //referrerUserInfo.Swings += referralRewardAmount;

                //referralEvent.ConfirmedAtUtc = DateTime.UtcNow;
                //referralEvent.RewardAmount = referralRewardAmount;
                //referralEvent.Status = Enums.Referrals.ReferralRewardStatus.Confirmed;

                await _uow.SaveChangesAsync();
        }
    }
}
