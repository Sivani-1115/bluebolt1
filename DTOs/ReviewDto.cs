using System.ComponentModel.DataAnnotations;

namespace SDGESGPlatform.API.DTOs
{
    public class ReviewDto
    {
        [Required]
        public int ProjectId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Range(1, 5)]
        public int Rating { get; set; }

        public string Comment { get; set; }
    }
}
