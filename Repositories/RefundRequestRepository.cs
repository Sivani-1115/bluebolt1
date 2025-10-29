using Microsoft.EntityFrameworkCore;
using SDGESGPlatform.API.Data;
using SDGESGPlatform.API.Models;

namespace SDGESGPlatform.API.Repositories
{
    public class RefundRequestRepository : IRefundRequestRepository
    {
        private readonly AppDbContext _context;

        public RefundRequestRepository(AppDbContext context) => _context = context;

        public async Task<RefundRequest> GetByIdAsync(int id) => await _context.RefundRequests.FindAsync(id);

        public async Task AddAsync(RefundRequest request)
        {
            _context.RefundRequests.Add(request);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(RefundRequest request)
        {
            _context.RefundRequests.Update(request);
            await _context.SaveChangesAsync();
        }
    }
}
