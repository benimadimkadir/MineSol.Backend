using MineSol.Backend.Dtos;
using MineSol.Backend.Entities;

namespace MineSol.Backend.Interfaces
{
    public interface IUserService
    {
        Task<int> AddSwing(string publicKey, int swingAmount);
        Task<bool> UpgradeTool(string publicKey, int upgradeAmount, string signature);
        Task<UserInfo> CheckUser(string publicKey);
        Task<bool> VerifyBuyByUserEntryStateAsync(
    string userPublicKey,
    ulong expectedSteps,
    ulong expectedRoundNumber,
    CancellationToken cancellationToken = default);
        Task<UserDataDto> GetUserData(string publicKey, CancellationToken cancellationToken);
        //private Task<bool> SaveAndReturnTrue();
        Task<bool> NewReferral(string referrer, string referral);
        Task<UserReferralRewards> GetReferralRewards(string publicKey,int page, int pageSize);
    }
}
