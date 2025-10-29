using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace SDGESGPlatform.API.Models
{
    public class Project
    {
        public int Id { get; set; }

        // 🔗 Explicit foreign key to User table
        [ForeignKey("Manager")]
        public int ManagerId { get; set; }

        public User Manager { get; set; }  // Navigation property

        public string Name { get; set; }
        public string Description { get; set; }
        public string Country { get; set; }
        public string Sector { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; }

        public decimal FundingTarget { get; set; }
        public decimal CurrentFunding { get; set; }
        public int CompletionPercentage { get; set; }
        public int BeneficiaryCount { get; set; }

        public List<int> TargetedSDGs { get; set; }
        public Dictionary<int, int> SDGProgressPerGoal { get; set; }
        public Dictionary<int, double> RelevanceWeightingPerSDG { get; set; }

        public List<string> ESGCategoryMapping { get; set; }
        public double ProjectCO2Impact { get; set; }
        public double ProjectLiteracyImpact { get; set; }
        public double ProjectCorruptionMitigation { get; set; }

        public string ProjectImage { get; set; }
        public List<string> Documents { get; set; }
        public List<string> TeamMembers { get; set; }

        public bool Refundable { get; set; }
        public bool VirtualInvestmentEnabled { get; set; }

        public ESGScore ESGScore { get; set; }
        public double SDGScore { get; set; }

        public List<Investment> Investments { get; set; }
        public List<Review> Reviews { get; set; }
    }
}
