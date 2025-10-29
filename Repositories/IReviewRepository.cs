using SDGESGPlatform.API.Models;

namespace SDGESGPlatform.API.Repositories
{
    public interface IReviewRepository
    {
        Task AddAsync(Review review);
        Task<List<Review>> GetByProjectIdAsync(int projectId);
        Task<Review> GetByIdAsync(int id);
        Task UpdateAsync(Review review);
        List<Review> GetAllSync();
    }
}
