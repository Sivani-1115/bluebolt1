using SDGESGPlatform.API.DTOs;
using SDGESGPlatform.API.Models;

namespace SDGESGPlatform.API.Services
{
    public interface IReviewService
    {
        Task<bool> SubmitReviewAsync(ReviewDto dto);
        Task<List<Review>> GetReviewsByProjectAsync(int projectId);
    }
}
