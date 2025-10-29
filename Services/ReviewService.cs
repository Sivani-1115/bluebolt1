using SDGESGPlatform.API.DTOs;
using SDGESGPlatform.API.Models;
using SDGESGPlatform.API.Repositories;

namespace SDGESGPlatform.API.Services
{
    public class ReviewService : IReviewService
    {
        private readonly IReviewRepository _repo;

        public ReviewService(IReviewRepository repo) => _repo = repo;

        public async Task<bool> SubmitReviewAsync(ReviewDto dto)
        {
            await _repo.AddAsync(new Review
            {
                ProjectId = dto.ProjectId,
                UserId = dto.UserId,
                Rating = dto.Rating,
                Comment = dto.Comment,
                Timestamp = DateTime.UtcNow,
                IsVisible = true
            });

            return true;
        }

        public async Task<List<Review>> GetReviewsByProjectAsync(int projectId)
        {
            return await _repo.GetByProjectIdAsync(projectId);
        }
    }
}
