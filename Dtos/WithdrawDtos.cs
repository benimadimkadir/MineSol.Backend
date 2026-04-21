namespace MineSol.Backend.Dtos
{
    public sealed class CreateFreeRewardWithdrawRequest
    {
        public string UserPublicKey { get; set; } = string.Empty;
    }

    public sealed class CreateFreeRewardWithdrawResponse
    {
        public string MessageBase64 { get; set; } = string.Empty;
        public string AuthoritySignatureBase64 { get; set; } = string.Empty;
        public string RecentBlockhash { get; set; } = string.Empty;
        public ulong AmountLamports { get; set; }
        public ulong ClaimId { get; set; }
        public string UserPublicKey { get; set; } = string.Empty;
        public string AuthorityPublicKey { get; set; } = string.Empty;
        public string VaultPda { get; set; } = string.Empty;
        public string UserEntryPda { get; set; } = string.Empty;
        public string ProgramId { get; set; } = string.Empty;
        public ulong LastValidBlockHeight { get; set; }
    }
}
