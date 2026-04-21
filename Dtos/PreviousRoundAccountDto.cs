namespace MineSol.Backend.Dtos
{
    public sealed class PreviousRoundAccountDto
    {
        public string Pda { get; set; } = string.Empty;
        public ulong RoundId { get; set; }
        public byte Status { get; set; }
        public string StatusText { get; set; } = string.Empty;
        public ulong GlobalCounter { get; set; }
        public ulong TotalCollectedLamports { get; set; }
        public ulong PrizeLamports { get; set; }
        public string RandomnessAccount { get; set; } = string.Empty;
        public ulong CommitSlot { get; set; }
        public ulong WinningCounter { get; set; }
        public bool PrizeClaimed { get; set; }
        public byte Bump { get; set; }
        public ulong Lamports { get; set; }
        public string OwnerProgram { get; set; } = string.Empty;
    }
}
