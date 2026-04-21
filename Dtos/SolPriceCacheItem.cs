namespace MineSol.Backend.Dtos
{
    public class SolPriceCacheItem
    {
        public decimal Price { get; set; }
        public int Mins { get; set; }
        public long CloseTime { get; set; }
        public DateTime FetchedAtUtc { get; set; }
    }
}
