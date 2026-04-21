namespace MineSol.Backend.Dtos
{
    public sealed class VaultAccountDto
    {
        public string Pda { get; set; } = string.Empty;
        public string Authority { get; set; } = string.Empty;
        public byte Bump { get; set; }
        public ulong Lamports { get; set; }
        public string OwnerProgram { get; set; } = string.Empty;
    }
}
