namespace SDGESGPlatform.API.DTOs
{
    public class CreateInvestmentDto
    {
        public int ProjectId { get; set; }
        public int UserId { get; set; }
        public decimal Amount { get; set; }
    }
}
