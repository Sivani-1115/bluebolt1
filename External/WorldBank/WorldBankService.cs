using System.Collections.Generic;

namespace SDGESGPlatform.API.External.WorldBank
{
    public class WorldBankService
    {
        // Simulated ESG data for demo purposes
        private readonly Dictionary<string, (double co2, double literacy, double corruption)> _countryIndicators =
            new() {
                { "India", (co2: 180.5, literacy: 74.4, corruption: 40.2) },
                { "USA", (co2: 450.2, literacy: 99.0, corruption: 22.5) },
                { "Germany", (co2: 220.1, literacy: 99.0, corruption: 18.3) },
                { "Brazil", (co2: 310.7, literacy: 93.2, corruption: 55.1) },
                { "Kenya", (co2: 95.3, literacy: 78.0, corruption: 60.4) }
            };

        public double GetCO2Emissions(string country)
        {
            return _countryIndicators.TryGetValue(country, out var data) ? data.co2 : 250.0;
        }

        public double GetLiteracyRate(string country)
        {
            return _countryIndicators.TryGetValue(country, out var data) ? data.literacy : 80.0;
        }

        public double GetCorruptionIndex(string country)
        {
            return _countryIndicators.TryGetValue(country, out var data) ? data.corruption : 50.0;
        }
    }
}
