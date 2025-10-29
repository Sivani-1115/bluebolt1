namespace SDGESGPlatform.API.DTOs
{
    public class RefundRequestDto
    {
        public int Id { get; set; }
        public int InvestmentId { get; set; }
        public int UserId { get; set; }
        public string Status { get; set; }
        public DateTime Timestamp { get; set; }
    }
}
