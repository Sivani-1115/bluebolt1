namespace SDGESGPlatform.API.Models
{
    public class Investment
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }
        public int UserId { get; set; }
        public decimal Amount { get; set; }
        public DateTime Timestamp { get; set; }

        public Project Project { get; set; }
        public User User { get; set; }
    }
}
