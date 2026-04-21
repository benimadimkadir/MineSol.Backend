namespace MineSol.Backend.Dtos
{
    public class ExpeditionSyncResult
    {
        public bool NewExpeditionDetected { get; set; }
        public int ExpeditionNumber { get; set; }
        public int ExpeditionId { get; set; } = 0;
        public PreviousRoundAccountDto? PreviousShiftPdaData { get; set; } = null;
        public CurrentRoundAccountDto? CurrentShiftPdaData { get; set;} = null;
    }
}
