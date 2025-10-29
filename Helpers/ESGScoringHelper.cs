using SDGESGPlatform.API.DTOs;
using SDGESGPlatform.API.Models;

namespace SDGESGPlatform.API.Helpers
{
    public static class ESGScoringHelper
    {
        public static ESGScore Calculate(WorldBankIndicators wb, ProjectDto dto)
        {
            double env = Normalize(wb.CO2Emissions - dto.ProjectCO2Impact, 0, 1000) +
                         Normalize(wb.RenewableEnergyPercent, 0, 100);
            double soc = Normalize(wb.LiteracyRate + dto.ProjectLiteracyImpact, 50, 100);
            double gov = Normalize(100 - (wb.CorruptionIndex - dto.ProjectCorruptionMitigation), 0, 100);

            env /= 2; // average of CO2 and renewable
            double total = (env + soc + gov) / 3;

            return new ESGScore
            {
                Environmental = Math.Round(env, 2),
                Social = Math.Round(soc, 2),
                Governance = Math.Round(gov, 2),
                TotalScore = Math.Round(total, 2)
            };
        }

        private static double Normalize(double value, double min, double max)
        {
            if (value < min) value = min;
            if (value > max) value = max;
            return ((value - min) / (max - min)) * 100;
        }
    }
}
