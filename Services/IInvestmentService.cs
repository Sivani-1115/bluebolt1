using SDGESGPlatform.API.DTOs;
using SDGESGPlatform.API.Models;

namespace SDGESGPlatform.API.Services
{
    public interface IInvestmentService
    {
        Task<bool> CreateInvestmentAsync(CreateInvestmentDto dto);
        Task<bool> RequestRefundAsync(int investmentId);
        Task<List<Investment>> GetUserInvestmentsAsync(int userId);
        Task<List<Investment>> GetInvestmentsByProjectAsync(int projectId);
        Task<List<Investment>> GetAllInvestmentsAsync();
    }
}
