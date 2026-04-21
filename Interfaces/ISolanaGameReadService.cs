using MineSol.Backend.Dtos;

namespace MineSol.Backend.Interfaces
{
    public interface ISolanaGameReadService
    {
        Task<VaultAccountDto> GetVaultAccountAsync(CancellationToken cancellationToken = default);

        Task<CurrentRoundAccountDto> GetCurrentRoundAccountAsync(CancellationToken cancellationToken = default);

        Task<PreviousRoundAccountDto> GetPreviousRoundAccountAsync(CancellationToken cancellationToken = default);

        Task<UserEntryAccountDto> GetUserEntryAccountAsync(
            string userPublicKey,
            CancellationToken cancellationToken = default);
        Task<bool> IsUserWinner(string userPublicKey, CancellationToken cancellationToken);
    }
}
