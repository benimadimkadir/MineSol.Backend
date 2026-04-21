namespace MineSol.Backend.Dtos
{
    public class UserDataDto
    {
        public UserEntryAccountDto UserPda { get; set; }
        public long UserTotalMined { get; set; }
        public int UserTotalSwings { get; set; }
        public bool IsWinner { get; set; }
        public ulong UserDataRent { get; set; } = 0;
    }
}
