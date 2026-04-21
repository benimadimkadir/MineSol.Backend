using System.Text.Json.Serialization;

namespace MineSol.Backend.Models
{
    public sealed class RpcRequest<TParams>
    {
        [JsonPropertyName("jsonrpc")]
        public string JsonRpc { get; set; } = "2.0";

        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("method")]
        public string Method { get; set; } = string.Empty;

        [JsonPropertyName("params")]
        public TParams? Params { get; set; }
    }
}
