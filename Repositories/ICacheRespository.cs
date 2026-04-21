namespace MineSol.Backend.Repositories
{
    public interface ICacheRespository
    {
        Task<int> GetCurrentExpeditionNumberAsync(CancellationToken cancellationToken = default);
        void SetCurrentExpeditionNumber(int expeditionNumber);
        void RemoveCurrentExpeditionNumber();
        Task<int> GetCurrentExpeditionIdAsync(CancellationToken cancellationToken = default);
    }
}
