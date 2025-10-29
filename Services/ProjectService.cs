using AutoMapper;
using SDGESGPlatform.API.DTOs;
using SDGESGPlatform.API.External.WorldBank;
using SDGESGPlatform.API.Helpers;
using SDGESGPlatform.API.Models;
using SDGESGPlatform.API.Repositories;

namespace SDGESGPlatform.API.Services
{
    public class ProjectService : IProjectService
    {
        private readonly IProjectRepository _repo;
        private readonly IMapper _mapper;
        private readonly IWorldBankService _wb;

        public ProjectService(IProjectRepository repo, IMapper mapper, IWorldBankService wb)
        {
            _repo = repo;
            _mapper = mapper;
            _wb = wb;
        }

        public async Task<ProjectDetailsDto> CreateProjectAsync(ProjectDto dto)
        {
            var project = _mapper.Map<Project>(dto);
            var wbData = await _wb.FetchIndicatorsAsync(dto.Country);

            project.ESGScore = ESGScoringHelper.Calculate(wbData, dto);
            project.SDGScore = SDGScoringHelper.Calculate(dto);

            await _repo.AddAsync(project);
            return _mapper.Map<ProjectDetailsDto>(project);
        }

        public async Task<ProjectDetailsDto> GetProjectByIdAsync(int id)
        {
            var project = await _repo.GetByIdAsync(id);
            return project == null ? null : _mapper.Map<ProjectDetailsDto>(project);
        }

        public async Task<List<ProjectDetailsDto>> GetAllProjectsAsync()
        {
            var projects = await _repo.GetAllAsync();
            return _mapper.Map<List<ProjectDetailsDto>>(projects);
        }

        public async Task<List<ProjectDto>> GetProjectsByManagerAsync(int managerId)
        {
            var projects = await _repo.GetByManagerIdAsync(managerId);
            return projects.Select(p => new ProjectDto
            {
                Id = p.Id,
                Name = p.Name,
                Sector = p.Sector,
                Country = p.Country,
                FundingTarget = p.FundingTarget,
                CurrentFunding = p.CurrentFunding,
                ManagerId = p.ManagerId
            }).ToList();
        }
    }
}
