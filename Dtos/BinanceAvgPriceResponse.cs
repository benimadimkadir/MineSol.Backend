namespace MineSol.Backend.Dtos
{
    public class BinanceAvgPriceResponse
    {
        public int Mins { get; set; }
        public string Price { get; set; } = "";
        public long CloseTime { get; set; }
    }
}
