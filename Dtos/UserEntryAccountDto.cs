namespace MineSol.Backend.Dtos
{
    public sealed class UserEntryAccountDto
    {
        public string Pda { get; set; } = string.Empty;
        public string User { get; set; } = string.Empty;
        public ulong RoundId { get; set; }
        public ulong StartRange { get; set; }
        public ulong EndRange { get; set; }
        public ulong IncrementsBought { get; set; }
        public bool Claimed { get; set; }
        public ulong LastClaimId { get; set; }
        public byte Bump { get; set; }
        public ulong Lamports { get; set; }
        public string OwnerProgram { get; set; } = string.Empty;
    }
}
