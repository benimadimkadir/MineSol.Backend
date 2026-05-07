namespace MineSol.Backend.Dtos
{
    public class UserReferralRewards
    {
        public List<UserReferralHistory>? UserReferralHistories { get; set; }
        public long TotalReferrals { get; set; }
        public decimal TotalMined { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
        public bool HasPreviousPage => PageNumber > 1;
        public bool HasNextPage => PageNumber < TotalPages;
    }
}
