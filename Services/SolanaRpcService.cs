using MineSol.Backend.Models;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
namespace MineSol.Backend.Services
{


    public interface ISolanaRpcService
    {
        Task<RpcAccountInfoResponse?> GetAccountInfoAsync(
            string publicKey,
            CancellationToken cancellationToken = default);
        Task<RpcSignatureStatusItem?> GetTransactionStatusAsync(
            string signature,
            CancellationToken cancellationToken = default);
        Task<bool> WaitForConfirmationAsync(
    string signature,
    int maxAttempts = 5,
    int delayMilliseconds= 30000,
    CancellationToken cancellationToken= default);
        Task<bool> IsTransactionConfirmedAsync(
    string signature,
    CancellationToken cancellationToken = default);
    }

    public sealed class SolanaRpcService : ISolanaRpcService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public SolanaRpcService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        public async Task<RpcAccountInfoResponse?> GetAccountInfoAsync(
            string publicKey,
            CancellationToken cancellationToken = default)
        {
            string? rpcUrl = _configuration["Solana:RpcUrl"];
            string commitment = _configuration["Solana:Commitment"] ?? "confirmed";
            string encoding = _configuration["Solana:Encoding"] ?? "base64";

            if (string.IsNullOrWhiteSpace(rpcUrl))
                throw new InvalidOperationException("Solana:RpcUrl environment variable is missing.");

            var requestBody = new RpcRequest<object[]>
            {
                Id = 1,
                Method = "getAccountInfo",
                Params =
                [
                    publicKey,
                new
                {
                    encoding,
                    commitment
                }
                ]
            };

            var json = JsonSerializer.Serialize(requestBody);
            using var content = new StringContent(json, Encoding.UTF8, "application/json");

            using var response = await _httpClient.PostAsync(rpcUrl, content, cancellationToken);
            response.EnsureSuccessStatusCode();

            var responseJson = await response.Content.ReadAsStringAsync(cancellationToken);

            var result = JsonSerializer.Deserialize<RpcAccountInfoResponse>(
                responseJson,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

            return result;
        }
        public async Task<RpcSignatureStatusItem?> GetTransactionStatusAsync(
            string signature,
            CancellationToken cancellationToken = default)
        {
            string? rpcUrl = _configuration["Solana:RpcUrl"];

            if (string.IsNullOrWhiteSpace(rpcUrl))
                throw new InvalidOperationException("Solana:RpcUrl environment variable is missing.");

            var requestBody = new RpcRequest<object[]>
            {
                Id = 1,
                Method = "getSignatureStatuses",
                Params =
                [
                    new[] { signature }
                ]
            };

            var json = JsonSerializer.Serialize(requestBody);
            using var content = new StringContent(json, Encoding.UTF8, "application/json");

            using var response = await _httpClient.PostAsync(rpcUrl, content, cancellationToken);
            response.EnsureSuccessStatusCode();

            var responseJson = await response.Content.ReadAsStringAsync(cancellationToken);

            var result = JsonSerializer.Deserialize<RpcSignatureStatusesResponse>(
                responseJson,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

            return result?.Result?.Value?.FirstOrDefault();
        }
        public async Task<bool> IsTransactionConfirmedAsync(
    string signature,
    CancellationToken cancellationToken = default)
        {
            var status = await GetTransactionStatusAsync(signature, cancellationToken);

            if (status?.Err != null)
                return false;

            return status?.ConfirmationStatus == "confirmed"
                || status?.ConfirmationStatus == "finalized";
        }
        public async Task<bool> WaitForConfirmationAsync(
    string signature,
    int maxAttempts = 5,
    int delayMilliseconds = 30000,
    CancellationToken cancellationToken = default)
        {
            for (int i = 0; i < maxAttempts; i++)
            {
                var status = await GetTransactionStatusAsync(signature, cancellationToken);

                if (status?.Err != null)
                    return false;

                if (status?.ConfirmationStatus == "confirmed" ||
                    status?.ConfirmationStatus == "finalized")
                    return true;

                await Task.Delay(delayMilliseconds, cancellationToken);
            }

            return false;
        }
    }
}
