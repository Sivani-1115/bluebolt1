namespace SDGESGPlatform.API.Services
{
    public interface IRefundService
    {
        Task<bool> ApproveRefundAsync(int refundId);
    }
}
