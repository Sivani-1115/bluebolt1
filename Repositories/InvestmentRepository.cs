using Microsoft.EntityFrameworkCore;
using SDGESGPlatform.API.Data;
using SDGESGPlatform.API.Models;

namespace SDGESGPlatform.API.Repositories
{
    public class InvestmentRepository : IInvestmentRepository
    {
        private readonly AppDbContext _context;

        public InvestmentRepository(AppDbContext context) => _context = context;

        public async Task<Investment> GetByIdAsync(int id) =>
            await _context.Investments.FindAsync(id);

        public async Task<List<Investment>> GetByUserIdAsync(int userId) =>
            await _context.Investments
                .Where(i => i.UserId == userId)
                .ToListAsync();

        public async Task<List<Investment>> GetByProjectIdAsync(int projectId) =>  // 🔹 NEW
            await _context.Investments
                .Where(i => i.ProjectId == projectId)
                .ToListAsync();

        public async Task<List<Investment>> GetAllAsync() =>  // 🔹 NEW
            await _context.Investments.ToListAsync();

        public async Task AddAsync(Investment investment)
        {
            _context.Investments.Add(investment);
            await _context.SaveChangesAsync();
        }

        public List<Investment> GetAllSync() => _context.Investments.ToList(); // Optional
    }
}
