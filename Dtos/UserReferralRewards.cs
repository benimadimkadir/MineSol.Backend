namespace MineSol.Backend.Dtos
{
    public class UserReferralRewards
    {
        public List<UserReferralHistory> userReferralHistories { get; set; }
        public long TotalReferrals { get; set; }
        public decimal TotalMined { get; set; }
    }
}
