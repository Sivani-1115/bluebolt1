using SDGESGPlatform.API.DTOs;

namespace SDGESGPlatform.API.Helpers
{
    public static class SDGScoringHelper
    {
        public static double Calculate(ProjectDto dto)
        {
            double totalWeight = dto.RelevanceWeightingPerSDG.Values.Sum();
            if (totalWeight == 0) return 0;

            double weightedSum = 0;
            foreach (var sdgId in dto.TargetedSDGs)
            {
                dto.SDGProgressPerGoal.TryGetValue(sdgId, out int progress);
                dto.RelevanceWeightingPerSDG.TryGetValue(sdgId, out double weight);
                weightedSum += progress * weight;
            }

            return Math.Round(weightedSum / totalWeight, 2);
        }
    }
}
