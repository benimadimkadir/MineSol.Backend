namespace MineSol.Backend.Interfaces
{
    public interface IGameService
    {
        Task<long> CalculateUserMined(string publicKey);
        Task<bool> CalculateEndedExpedition(int expeditionNumber);
        Task<bool> CreateNewExpedition();
    }
}
