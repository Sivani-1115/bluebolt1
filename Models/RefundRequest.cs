namespace SDGESGPlatform.API.Models
{
    public class RefundRequest
    {
        public int Id { get; set; }
        public int InvestmentId { get; set; }
        public int UserId { get; set; }
        public string Status { get; set; } // Pending, Approved, Rejected
        public DateTime Timestamp { get; set; }

        public Investment Investment { get; set; }
        public User User { get; set; }
    }
}
