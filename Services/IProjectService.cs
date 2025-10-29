using SDGESGPlatform.API.DTOs;

namespace SDGESGPlatform.API.Services
{
    public interface IProjectService
    {
        Task<ProjectDetailsDto> CreateProjectAsync(ProjectDto dto);
        Task<ProjectDetailsDto> GetProjectByIdAsync(int id);
        Task<List<ProjectDetailsDto>> GetAllProjectsAsync();
        Task<List<ProjectDto>> GetProjectsByManagerAsync(int managerId);

    }
}
