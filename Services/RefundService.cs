using SDGESGPlatform.API.Repositories;

namespace SDGESGPlatform.API.Services
{
    public class RefundService : IRefundService
    {
        private readonly IRefundRequestRepository _refundRepo;
        private readonly IInvestmentRepository _investRepo;
        private readonly IUserRepository _userRepo;

        public RefundService(IRefundRequestRepository refundRepo, IInvestmentRepository investRepo, IUserRepository userRepo)
        {
            _refundRepo = refundRepo;
            _investRepo = investRepo;
            _userRepo = userRepo;
        }

        public async Task<bool> ApproveRefundAsync(int refundId)
        {
            var refund = await _refundRepo.GetByIdAsync(refundId);
            if (refund == null || refund.Status == "Approved") return false;

            var investment = await _investRepo.GetByIdAsync(refund.InvestmentId);
            var user = await _userRepo.GetByIdAsync(refund.UserId);

            user.WalletBalance += investment.Amount;
            refund.Status = "Approved";

            await _userRepo.UpdateAsync(user);
            await _refundRepo.UpdateAsync(refund);
            return true;
        }
    }
}
