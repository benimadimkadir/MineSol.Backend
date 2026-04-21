namespace MineSol.Backend.Dtos
{
    public sealed class MarkWithdrawBroadcastedRequest
    {
        public string PublicKey { get; set; } = string.Empty;
        public ulong ClaimId { get; set; }
        public string TransactionSignature { get; set; } = string.Empty;
        public long LastValidBlockHeight { get; set; }
    }
}
