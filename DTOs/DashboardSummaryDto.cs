namespace SDGESGPlatform.API.DTOs
{
    public class DashboardSummaryDto
    {
        public double GlobalESGIndex { get; set; }
        public int TotalProjects { get; set; }
        public decimal TotalInvestments { get; set; }
        public double AverageSDGScore { get; set; }
        public Dictionary<int, int> SDGProgressAggregate { get; set; }
        public List<ProjectDetailsDto> TopRatedProjects { get; set; }
        public List<ProjectDetailsDto> MostFundedProjects { get; set; }
    }
}
