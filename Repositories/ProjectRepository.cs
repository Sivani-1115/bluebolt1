using Microsoft.EntityFrameworkCore;
using SDGESGPlatform.API.Data;
using SDGESGPlatform.API.Models;

namespace SDGESGPlatform.API.Repositories
{
    public class ProjectRepository : IProjectRepository
    {
        private readonly AppDbContext _context;

        public ProjectRepository(AppDbContext context) => _context = context;

        public async Task<Project> GetByIdAsync(int id) => await _context.Projects.FindAsync(id);

        public async Task<List<Project>> GetAllAsync() => await _context.Projects.ToListAsync();

        public List<Project> GetAllSync() => _context.Projects.ToList();

        public async Task AddAsync(Project project)
        {
            _context.Projects.Add(project);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Project project)
        {
            _context.Projects.Update(project);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Project project)
        {
            _context.Projects.Remove(project);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Project>> GetByManagerIdAsync(int managerId)
        {
            return await _context.Projects
                .Where(p => p.ManagerId == managerId)
                .ToListAsync();
        }
    }
}
