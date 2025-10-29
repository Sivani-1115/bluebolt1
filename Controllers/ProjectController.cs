using Microsoft.AspNetCore.Mvc;
using SDGESGPlatform.API.DTOs;
using SDGESGPlatform.API.Services;

namespace SDGESGPlatform.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProjectController : ControllerBase
    {
        private readonly IProjectService _projectService;

        public ProjectController(IProjectService projectService)
        {
            _projectService = projectService;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ProjectDto dto)
        {
            // ManagerId is passed directly from frontend in dto
            var result = await _projectService.CreateProjectAsync(dto);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _projectService.GetProjectByIdAsync(id);
            return result == null ? NotFound() : Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _projectService.GetAllProjectsAsync();
            return Ok(result);
        }

        [HttpGet("my")]
        public async Task<IActionResult> GetMyProjects([FromQuery] int managerId)
        {
            // ManagerId is passed as query param: /api/project/my?managerId=101
            var result = await _projectService.GetProjectsByManagerAsync(managerId);
            return Ok(result);
        }
    }
}
