using System.Text.Json.Serialization;

namespace MineSol.Backend.Models
{

    public sealed class RpcAccountInfoResponse
    {
        [JsonPropertyName("jsonrpc")]
        public string JsonRpc { get; set; } = string.Empty;

        [JsonPropertyName("result")]
        public RpcAccountInfoResult? Result { get; set; }

        [JsonPropertyName("id")]
        public int Id { get; set; }
    }

    public sealed class RpcAccountInfoResult
    {
        [JsonPropertyName("context")]
        public RpcContext? Context { get; set; }

        [JsonPropertyName("value")]
        public RpcAccountValue? Value { get; set; }
    }

    public sealed class RpcContext
    {
        [JsonPropertyName("apiVersion")]
        public string ApiVersion { get; set; } = string.Empty;

        [JsonPropertyName("slot")]
        public ulong Slot { get; set; }
    }

    public sealed class RpcAccountValue
    {
        [JsonPropertyName("lamports")]
        public ulong Lamports { get; set; }

        [JsonPropertyName("owner")]
        public string Owner { get; set; } = string.Empty;

        [JsonPropertyName("data")]
        public string[] Data { get; set; } = [];

        [JsonPropertyName("executable")]
        public bool Executable { get; set; }

        [JsonPropertyName("rentEpoch")]
        public ulong RentEpoch { get; set; }

        [JsonPropertyName("space")]
        public ulong Space { get; set; }
    }
}
