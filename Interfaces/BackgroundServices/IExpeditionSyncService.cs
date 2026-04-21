using MineSol.Backend.Dtos;

namespace MineSol.Backend.Interfaces.BackgroundServices
{
    public interface IExpeditionSyncService
    {
        Task<ExpeditionSyncResult> TrySyncNewExpeditionAsync(CancellationToken cancellationToken = default);
        Task<ExpeditionSyncResult> TryRecoveryExpeditionAsync(CancellationToken cancellationToken = default);
    }


}
