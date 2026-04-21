using MineSol.Backend.Enums.Referrals;

namespace MineSol.Backend.Entities
{
    public class ReferralRewardEvent : BaseEntity
    {

        public int ReferrerUserId { get; set; }
        public AppUser ReferrerUser { get; set; } = null!;

        public int ReferredUserId { get; set; }
        public AppUser ReferredUser { get; set; } = null!;

        public ReferralRewardSource Source { get; set; }

        // Idempotency / duplicate protection
        public string SourceReference { get; set; } = null!;
        // examples:
        // tx signature
        // free-mine accrual id
        // roundId:userPublicKey:eventType

        // What referred user gained
        public ulong TriggerAmount { get; set; }

        // What referrer earns
        public ulong RewardAmount { get; set; }

        public ReferralRewardStatus Status { get; set; }

        public DateTime CreatedAtUtc { get; set; }
        public DateTime? ConfirmedAtUtc { get; set; }
        public DateTime? PaidAtUtc { get; set; }
    }
}
