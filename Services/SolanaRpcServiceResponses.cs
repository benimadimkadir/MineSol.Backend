namespace MineSol.Backend.Services
{
    public class SolanaRpcServiceResponses
    {
    }
    public class RpcSignatureStatusesResponse
    {
        public string Jsonrpc { get; set; } = string.Empty;
        public RpcSignatureStatusesResult? Result { get; set; }
        public int Id { get; set; }
    }

    public class RpcSignatureStatusesResult
    {
        public RpcContext? Context { get; set; }
        public List<RpcSignatureStatusItem?> Value { get; set; } = new();
    }

    public class RpcContext
    {
        public long Slot { get; set; }
    }

    public class RpcSignatureStatusItem
    {
        public string? ConfirmationStatus { get; set; }
        public object? Err { get; set; }
        public long? Slot { get; set; }
    }
}
