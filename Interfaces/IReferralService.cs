namespace MineSol.Backend.Interfaces
{
    public interface IReferralService
    {
        Task ProcessReferralRewardAsync(string userPublicKey,int upgradeAmount,string signature);
        Task<bool> NewReferral(string referrer, string referral);
    }
}
