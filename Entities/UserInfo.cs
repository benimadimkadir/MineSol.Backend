namespace MineSol.Backend.Entities
{
    public class UserInfo : BaseEntity
    {
        public required string PublicKey { get; set; }
        public long TotalFreeMined { get; set; } = 0;
        public int Swings { get; set; } = 0;
        public int Expedition { get; set; } = 0;
        public int ToolUpgradeAmount { get; set; } = 0;
        public DateTimeOffset? LastSwingTime { get; set; }
        public ulong LastClaimId { get; set; } =(ulong)0;
        public byte[] RowVersion { get; set; } = default!;
        public ICollection<Withdraw> Withdraws { get; set; } = new List<Withdraw>();
        public ICollection<UserExpedition> UserExpeditions { get; set; } = new List<UserExpedition>();
        public ICollection<UpgradeTool>? UpgradeTools { get; set; }

    }
}
