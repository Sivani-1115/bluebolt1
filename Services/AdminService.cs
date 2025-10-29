using SDGESGPlatform.API.Repositories;

namespace SDGESGPlatform.API.Services
{
    public class AdminService : IAdminService
    {
        private readonly IProjectRepository _projRepo;
        private readonly IUserRepository _userRepo;
        private readonly IRefundRequestRepository _refundRepo;
        private readonly IReviewRepository _reviewRepo;

        public AdminService(IProjectRepository projRepo, IUserRepository userRepo, IRefundRequestRepository refundRepo, IReviewRepository reviewRepo)
        {
            _projRepo = projRepo;
            _userRepo = userRepo;
            _refundRepo = refundRepo;
            _reviewRepo = reviewRepo;
        }

        public async Task<bool> DeleteProjectAsync(int id)
        {
            var project = await _projRepo.GetByIdAsync(id);
            if (project == null) return false;
            await _projRepo.DeleteAsync(project);
            return true;
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            var user = await _userRepo.GetByIdAsync(id);
            if (user == null) return false;
            await _userRepo.DeleteAsync(user);
            return true;
        }

        public async Task<bool> ApproveRefundAsync(int id)
        {
            var refund = await _refundRepo.GetByIdAsync(id);
            if (refund == null || refund.Status == "Approved") return false;

            refund.Status = "Approved";
            await _refundRepo.UpdateAsync(refund);
            return true;
        }

        public async Task<bool> ToggleReviewVisibilityAsync(int reviewId)
        {
            var review = await _reviewRepo.GetByIdAsync(reviewId);
            if (review == null) return false;

            review.IsVisible = !review.IsVisible;
            await _reviewRepo.UpdateAsync(review);
            return true;
        }
    }
}
