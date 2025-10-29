using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SDGESGPlatform.API.Services;

namespace SDGESGPlatform.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService _dashboardService;

        public DashboardController(IDashboardService dashboardService) => _dashboardService = dashboardService;

        //[Authorize(Roles="User")]
        [HttpGet("summary")]
        public IActionResult GetSummary()
        {
            var summary = _dashboardService.GetSummary();
            return Ok(summary);
        }
        //[Authorize]
        [HttpGet("debug-claims")]
        public IActionResult DebugClaims()
        {
            var claims = User.Claims.Select(c => new { c.Type, c.Value }).ToList();
            return Ok(claims);
        }

    }
}
