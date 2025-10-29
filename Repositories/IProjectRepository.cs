using SDGESGPlatform.API.Models;

namespace SDGESGPlatform.API.Repositories
{
    public interface IProjectRepository
    {
        Task<Project> GetByIdAsync(int id);
        Task<List<Project>> GetAllAsync();
        List<Project> GetAllSync();
        Task AddAsync(Project project);
        Task UpdateAsync(Project project);
        Task DeleteAsync(Project project);
        Task<List<Project>> GetByManagerIdAsync(int managerId);

    }
}
