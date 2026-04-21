namespace MineSol.Backend.Entities
{
    public class ReferralBalance : BaseEntity
    {

        public int UserId { get; set; }
        public AppUser User { get; set; } = null!;

        public decimal PendingAmount { get; set; }
        public decimal ConfirmedAmount { get; set; }
        public decimal PaidAmount { get; set; }

        public DateTime UpdatedAtUtc { get; set; }
        public long TotalReferral {  get; set; }
        public byte[] RowVersion { get; set; } = default!;
    }
}
