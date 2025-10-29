using SDGESGPlatform.API.External.WorldBank;
using SDGESGPlatform.API.Models;

namespace SDGESGPlatform.API.Services
{
    public class WorldBankService : IWorldBankService
    {
        public async Task<WorldBankIndicators> FetchIndicatorsAsync(string country)
        {
            // Stubbed for demo — replace with actual API call
            return new WorldBankIndicators
            {
                CO2Emissions = 500,
                LiteracyRate = 85,
                CorruptionIndex = 35,
                RenewableEnergyPercent = 22
            };
        }
    }
}
