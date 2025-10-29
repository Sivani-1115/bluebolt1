using SDGESGPlatform.API.Models;

namespace SDGESGPlatform.API.Repositories
{
    public interface IRefundRequestRepository
    {
        Task<RefundRequest> GetByIdAsync(int id);
        Task AddAsync(RefundRequest request);
        Task UpdateAsync(RefundRequest request);
    }
}
