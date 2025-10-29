using System.ComponentModel.DataAnnotations;

namespace SDGESGPlatform.API.DTOs
{
    public class ProjectDto
    {
        public int Id { get; set; }
        public int ManagerId { get; set; }
        [Required]
        public string Name { get; set; }

        [Required]
        public string Description { get; set; }

        [Required]
        public string Country { get; set; }

        public string Sector { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        [Required]
        public string Status { get; set; }

        [Required]
        public decimal FundingTarget { get; set; }

        public decimal CurrentFunding { get; set; }

        public int CompletionPercentage { get; set; }

        public int BeneficiaryCount { get; set; }

        public List<int> TargetedSDGs { get; set; } = new();

        public Dictionary<int, int> SDGProgressPerGoal { get; set; } = new();

        public Dictionary<int, double> RelevanceWeightingPerSDG { get; set; } = new();

        public List<string> ESGCategoryMapping { get; set; } = new();

        public double ProjectCO2Impact { get; set; }

        public double ProjectLiteracyImpact { get; set; }

        public double ProjectCorruptionMitigation { get; set; }

        public string ProjectImage { get; set; }

        public List<string> Documents { get; set; } = new();

        public List<string> TeamMembers { get; set; } = new();

        public bool Refundable { get; set; }

        public bool VirtualInvestmentEnabled { get; set; }
    }
}
