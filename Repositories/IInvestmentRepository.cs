using SDGESGPlatform.API.Models;

namespace SDGESGPlatform.API.Repositories
{
    public interface IInvestmentRepository
    {
        Task<Investment> GetByIdAsync(int id);
        Task<List<Investment>> GetByUserIdAsync(int userId);
        Task<List<Investment>> GetByProjectIdAsync(int projectId);  // NEW
        Task<List<Investment>> GetAllAsync();                       // NEW
        Task AddAsync(Investment investment);

        List<Investment> GetAllSync(); // Optional legacy method
    }
}
