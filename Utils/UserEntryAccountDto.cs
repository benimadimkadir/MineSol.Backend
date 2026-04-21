namespace MineSol.Backend.Utils
{
    public sealed class UserEntryAccountDto
    {
        public string User { get; set; } = string.Empty;
        public ulong RoundId { get; set; }
        public ulong StartRange { get; set; }
        public ulong EndRange { get; set; }
        public ulong IncrementsBought { get; set; }
        public bool Claimed { get; set; }
        public byte Bump { get; set; }
    }
}
