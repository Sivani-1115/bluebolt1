using SDGESGPlatform.API.DTOs;
using SDGESGPlatform.API.Models;
using SDGESGPlatform.API.Repositories;

namespace SDGESGPlatform.API.Services
{
    public class InvestmentService : IInvestmentService
    {
        private readonly IInvestmentRepository _investRepo;
        private readonly IProjectRepository _projRepo;
        private readonly IUserRepository _userRepo;
        private readonly IRefundRequestRepository _refundRepo;

        public InvestmentService(
            IInvestmentRepository investRepo,
            IProjectRepository projRepo,
            IUserRepository userRepo,
            IRefundRequestRepository refundRepo)
        {
            _investRepo = investRepo;
            _projRepo = projRepo;
            _userRepo = userRepo;
            _refundRepo = refundRepo;
        }

        public async Task<bool> CreateInvestmentAsync(CreateInvestmentDto dto)
        {
            var user = await _userRepo.GetByIdAsync(dto.UserId);
            var project = await _projRepo.GetByIdAsync(dto.ProjectId);

            if (user == null || project == null || dto.Amount <= 0 || user.WalletBalance < dto.Amount)
                return false;

            user.WalletBalance -= dto.Amount;
            project.CurrentFunding += dto.Amount;

            var investment = new Investment
            {
                ProjectId = dto.ProjectId,
                UserId = dto.UserId,
                Amount = dto.Amount,
                Timestamp = DateTime.UtcNow
            };

            await _investRepo.AddAsync(investment);
            await _userRepo.UpdateAsync(user);
            await _projRepo.UpdateAsync(project);

            return true;
        }

        public async Task<bool> RequestRefundAsync(int investmentId)
        {
            var investment = await _investRepo.GetByIdAsync(investmentId);
            if (investment == null) return false;

            var refund = new RefundRequest
            {
                InvestmentId = investmentId,
                UserId = investment.UserId,
                Status = "Pending",
                Timestamp = DateTime.UtcNow
            };

            await _refundRepo.AddAsync(refund);
            return true;
        }

        public async Task<List<Investment>> GetUserInvestmentsAsync(int userId)
        {
            return await _investRepo.GetByUserIdAsync(userId);
        }

        public async Task<List<Investment>> GetInvestmentsByProjectAsync(int projectId)
        {
            return await _investRepo.GetByProjectIdAsync(projectId);
        }

        public async Task<List<Investment>> GetAllInvestmentsAsync()
        {
            return await _investRepo.GetAllAsync();
        }
    }
}
