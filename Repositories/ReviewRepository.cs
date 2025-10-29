using Microsoft.EntityFrameworkCore;
using SDGESGPlatform.API.Data;
using SDGESGPlatform.API.Models;

namespace SDGESGPlatform.API.Repositories
{
    public class ReviewRepository : IReviewRepository
    {
        private readonly AppDbContext _context;

        public ReviewRepository(AppDbContext context) => _context = context;

        public async Task AddAsync(Review review)
        {
            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Review>> GetByProjectIdAsync(int projectId) =>
            await _context.Reviews.Where(r => r.ProjectId == projectId && r.IsVisible).ToListAsync();

        public async Task<Review> GetByIdAsync(int id) => await _context.Reviews.FindAsync(id);

        public async Task UpdateAsync(Review review)
        {
            _context.Reviews.Update(review);
            await _context.SaveChangesAsync();
        }

        public List<Review> GetAllSync() => _context.Reviews.ToList();
    }
}
