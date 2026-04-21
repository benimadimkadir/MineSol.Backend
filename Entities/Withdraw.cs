namespace MineSol.Backend.Entities
{
    public class Withdraw : BaseEntity
    {
        public required ulong ClaimId { get; set; }
        public int UserInfoId { get; set; }
        public UserInfo? UserInfo { get; set; }
        public string? TransactionSignature { get; set; }
        public required DateTime WithdrawDate { get; set; }
        public required ulong WithdrawAmount { get; set; }
        public bool IsConfirmed { get; set; }
        public long? LastValidBlockHeight { get; set; }

        public bool IsFailed { get; set; }
        public string? FailureReason { get; set; }
    }
}
