using AutoMapper;
using SDGESGPlatform.API.DTOs;
using SDGESGPlatform.API.Models;
using SDGESGPlatform.API.Repositories;

namespace SDGESGPlatform.API.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly IProjectRepository _projRepo;
        private readonly IInvestmentRepository _investRepo;
        private readonly IReviewRepository _reviewRepo;
        private readonly IMapper _mapper;

        public DashboardService(
            IProjectRepository projRepo,
            IInvestmentRepository investRepo,
            IReviewRepository reviewRepo,
            IMapper mapper)
        {
            _projRepo = projRepo;
            _investRepo = investRepo;
            _reviewRepo = reviewRepo;
            _mapper = mapper;
        }

        public DashboardSummaryDto GetSummary()
        {
            var projects = _projRepo.GetAllSync();
            var investments = _investRepo.GetAllSync();
            var reviews = _reviewRepo.GetAllSync();

            var totalESG = projects.Sum(p => p.ESGScore.TotalScore);
            var totalSDG = projects.Sum(p => p.SDGScore);
            var totalFunding = investments.Sum(i => i.Amount);

            var sdgAggregate = new Dictionary<int, int>();
            foreach (var p in projects)
            {
                foreach (var kvp in p.SDGProgressPerGoal)
                {
                    if (!sdgAggregate.ContainsKey(kvp.Key))
                        sdgAggregate[kvp.Key] = 0;
                    sdgAggregate[kvp.Key] += kvp.Value;
                }
            }

            var topRated = projects
                .OrderByDescending(p => reviews.Where(r => r.ProjectId == p.Id && r.IsVisible).Average(r => r.Rating))
                .Take(5)
                .ToList();

            var mostFunded = projects
                .OrderByDescending(p => p.CurrentFunding)
                .Take(5)
                .ToList();

            return new DashboardSummaryDto
            {
                GlobalESGIndex = projects.Count > 0 ? totalESG / projects.Count : 0,
                AverageSDGScore = projects.Count > 0 ? totalSDG / projects.Count : 0,
                TotalProjects = projects.Count,
                TotalInvestments = totalFunding,
                SDGProgressAggregate = sdgAggregate,
                TopRatedProjects = topRated.Select(p => new ProjectDetailsDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Country = p.Country,
                    Sector = p.Sector,
                    Description = p.Description,
                    FundingTarget = p.FundingTarget,
                    CurrentFunding = p.CurrentFunding,
                    CompletionPercentage = p.CompletionPercentage,
                    BeneficiaryCount = p.BeneficiaryCount,
                    Status = p.Status,
                    StartDate = p.StartDate,
                    EndDate = p.EndDate,
                    TargetedSDGs = p.TargetedSDGs,
                    SDGProgressPerGoal = p.SDGProgressPerGoal,
                    RelevanceWeightingPerSDG = p.RelevanceWeightingPerSDG,
                    ESGCategoryMapping = p.ESGCategoryMapping,
                    ProjectCO2Impact = p.ProjectCO2Impact,
                    ProjectLiteracyImpact = p.ProjectLiteracyImpact,
                    ProjectCorruptionMitigation = p.ProjectCorruptionMitigation,
                    ProjectImage = p.ProjectImage,
                    Documents = p.Documents,
                    TeamMembers = p.TeamMembers,
                    Refundable = p.Refundable,
                    VirtualInvestmentEnabled = p.VirtualInvestmentEnabled,
                    ESGScore = _mapper.Map<ESGScoreDto>(p.ESGScore),
                    SDGScore = p.SDGScore
                }).ToList(),
                MostFundedProjects = mostFunded.Select(p => new ProjectDetailsDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Country = p.Country,
                    Sector = p.Sector,
                    Description = p.Description,
                    FundingTarget = p.FundingTarget,
                    CurrentFunding = p.CurrentFunding,
                    CompletionPercentage = p.CompletionPercentage,
                    BeneficiaryCount = p.BeneficiaryCount,
                    Status = p.Status,
                    StartDate = p.StartDate,
                    EndDate = p.EndDate,
                    TargetedSDGs = p.TargetedSDGs,
                    SDGProgressPerGoal = p.SDGProgressPerGoal,
                    RelevanceWeightingPerSDG = p.RelevanceWeightingPerSDG,
                    ESGCategoryMapping = p.ESGCategoryMapping,
                    ProjectCO2Impact = p.ProjectCO2Impact,
                    ProjectLiteracyImpact = p.ProjectLiteracyImpact,
                    ProjectCorruptionMitigation = p.ProjectCorruptionMitigation,
                    ProjectImage = p.ProjectImage,
                    Documents = p.Documents,
                    TeamMembers = p.TeamMembers,
                    Refundable = p.Refundable,
                    VirtualInvestmentEnabled = p.VirtualInvestmentEnabled,
                    ESGScore = _mapper.Map<ESGScoreDto>(p.ESGScore),
                    SDGScore = p.SDGScore
                }).ToList()
            };
        }
    }
}
