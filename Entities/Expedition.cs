namespace MineSol.Backend.Entities
{
    public class Expedition : BaseEntity
    {
        // optional display number
        public int ExpeditionNumber { get; set; }

        public long TotalTreasureLamports { get; set; } = 0;
        public long WinnerPrizeLamports { get; set; } = 0;
        public long SharedRewardPoolLamports { get; set; } = 0;

        public long TotalSwings { get; set; } = 0;

        public bool RandomnessRevealed { get; set; } = false;
        public bool RewardsDistributed { get; set; } = false;

        public DateTimeOffset StartedAtUtc { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset? EndedAtUtc { get; set; }
        public uint Version { get; set; }

        public ICollection<UserExpedition> UserExpeditions { get; set; } = new List<UserExpedition>();
    }
}
