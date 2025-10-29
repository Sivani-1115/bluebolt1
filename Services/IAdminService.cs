namespace SDGESGPlatform.API.Services
{
    public interface IAdminService
    {
        Task<bool> DeleteProjectAsync(int id);
        Task<bool> DeleteUserAsync(int id);
        Task<bool> ApproveRefundAsync(int id);
        Task<bool> ToggleReviewVisibilityAsync(int reviewId);
    }
}
