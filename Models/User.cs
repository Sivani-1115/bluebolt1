namespace SDGESGPlatform.API.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string Role { get; set; }
        public decimal WalletBalance { get; set; }

        public List<Investment> Investments { get; set; }
        public List<Review> Reviews { get; set; }
    }
}
