namespace MineSol.Backend.Entities
{
    public class UserExpedition : BaseEntity
    {

        public int UserInfoId { get; set; }
        public UserInfo UserInfo { get; set; } = null!;

        public int ExpeditionId { get; set; }
        public Expedition Expedition { get; set; } = null!;

        public required string PublicKey { get; set; }

        // frozen swing amount for this expedition
        public int SwingCount { get; set; } = 0;

        // amount earned from shared pool
        public long SharedRewardLamports { get; set; } = 0;

        // optional if you also want to track winner
        public bool IsWinner { get; set; } = false;
        public int ToolUpgradeAmount { get; set; } = 0;

        public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
        public UpgradeTool? UpgradeTool { get; set; }
    }
}
