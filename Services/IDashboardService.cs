using SDGESGPlatform.API.DTOs;

namespace SDGESGPlatform.API.Services
{
    public interface IDashboardService
    {
        DashboardSummaryDto GetSummary();
    }
}
