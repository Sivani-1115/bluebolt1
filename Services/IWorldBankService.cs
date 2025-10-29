using SDGESGPlatform.API.Models;

namespace SDGESGPlatform.API.Services
{
    public interface IWorldBankService
    {
        Task<WorldBankIndicators> FetchIndicatorsAsync(string country);
    }
}
