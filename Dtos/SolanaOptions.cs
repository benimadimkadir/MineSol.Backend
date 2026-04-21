namespace MineSol.Backend.Dtos
{
    public sealed class SolanaOptions
    {
        public string RpcUrl { get; set; } = string.Empty;
        public string ProgramId { get; set; } = string.Empty;
        public string AuthoritySecretKeyBase58 { get; set; } = string.Empty;
    }
}
