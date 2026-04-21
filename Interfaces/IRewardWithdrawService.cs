using MineSol.Backend.Dtos;

namespace MineSol.Backend.Interfaces
{
    public interface IRewardWithdrawService
    {
        Task<CreateFreeRewardWithdrawResponse> CreateFreeRewardWithdrawAsync(
        string userPublicKey,
        CancellationToken cancellationToken = default);
        Task<bool> AddWithdrawSignature(string publicKey, ulong claimId, string signature);
        Task MarkWithdrawBroadcastedAsync(
    string userPublicKey,
    ulong claimId,
    string transactionSignature,
    long lastValidBlockHeight,
    CancellationToken cancellationToken = default);
    }
}
