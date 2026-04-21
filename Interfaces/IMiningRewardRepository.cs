namespace MineSol.Backend.Interfaces
{
    public sealed class OffChainWithdrawApproval
    {
        public ulong AmountLamports { get; set; }
        public ulong NextClaimId { get; set; }
    }

    public interface IMiningRewardRepository
    {
        Task<OffChainWithdrawApproval> GetWithdrawApprovalAsync(
            string userPublicKey,
            CancellationToken cancellationToken = default);

        Task MarkWithdrawMessageIssuedAsync(
            string userPublicKey,
            ulong claimId,
            ulong amountLamports,
            CancellationToken cancellationToken = default);
    }
}
