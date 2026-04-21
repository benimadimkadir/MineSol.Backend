namespace MineSol.Backend.Dtos
{
    public class UserReferralHistory
    {
        public string ReferredUserPublicKey { get; set; }
        public ulong RewardAmount { get; set; }
        public DateTime DateTime { get; set; }
    }
}
