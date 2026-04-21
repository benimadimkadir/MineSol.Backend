namespace MineSol.Backend.Entities
{
    public class UpgradeTool : BaseEntity
    {
        public int UserInfoId { get; set; }
        public UserInfo? UserInfo { get; set; }
        public int UserExpeditionId { get; set; }
        public UserExpedition? UserExpedition { get; set; }
        public string? TransactionSignature { get; set; }
        public required DateTime UpgradeDate { get; set; }
        public required int UpgradeAmount { get; set; }
        public bool IsConfirmed { get; set; }
        public long? LastValidBlockHeight { get; set; }
        public int SwingAmount { get; set; }

        public bool IsFailed { get; set; }
        public string? FailureReason { get; set; }
    }
}
