using MineSol.Backend.Dtos;

namespace MineSol.Backend.Interfaces
{
    public interface ICurrentExpeditionCacheService
    {
        Task<int> GetCurrentExpeditionNumberAsync(CancellationToken cancellationToken = default);
        void SetCurrentExpeditionNumber(int expeditionNumber);
        void RemoveCurrentExpeditionNumber();
        Task<int> GetCurrentExpeditionIdAsync(CancellationToken cancellationToken = default);
        PreviousRoundAccountDto GetPreviousShift(CancellationToken cancellationToken = default);
        void SetPreviousShiftPda(PreviousRoundAccountDto previousShiftPdaData);
        void RemovePreviousShiftPdaData();
        CurrentRoundAccountDto GetCurrentShift(CancellationToken cancellationToken = default);
    }
}
