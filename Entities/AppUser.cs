namespace MineSol.Backend.Entities
{
    public class AppUser : BaseEntity
    {
        public string PublicKey { get; set; } = null!; // unique

        public int? ReferredByUserId { get; set; }
        public AppUser? ReferredByUser { get; set; }

        public DateTime CreatedAtUtc { get; set; }

        public ICollection<AppUser> ReferredUsers { get; set; } = new List<AppUser>();
        public ReferralBalance? ReferralBalance { get; set; }
        public ICollection<ReferralRewardEvent> ReferralRewardEventsAsReferrer { get; set; } = new List<ReferralRewardEvent>();
        public ICollection<ReferralRewardEvent> ReferralRewardEventsAsReferred { get; set; } = new List<ReferralRewardEvent>();
    }
}
