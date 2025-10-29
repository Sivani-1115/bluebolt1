namespace SDGESGPlatform.API.Models
{
    public class Review
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }
        public int UserId { get; set; }
        public int Rating { get; set; } // 1–5
        public string Comment { get; set; }
        public DateTime Timestamp { get; set; }
        public bool IsVisible { get; set; }

        public Project Project { get; set; }
        public User User { get; set; }
    }
}
