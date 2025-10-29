using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SDGESGPlatform.API.Services;

namespace SDGESGPlatform.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    //[Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _adminService;

        public AdminController(IAdminService adminService) => _adminService = adminService;

        [HttpDelete("project/{id}")]
        public async Task<IActionResult> DeleteProject(int id)
        {
            var success = await _adminService.DeleteProjectAsync(id);
            return success ? Ok("Project deleted") : NotFound("Project not found");
        }

        [HttpDelete("user/{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var success = await _adminService.DeleteUserAsync(id);
            return success ? Ok("User deleted") : NotFound("User not found");
        }

        [HttpPost("refund/approve/{id}")]
        public async Task<IActionResult> ApproveRefund(int id)
        {
            var success = await _adminService.ApproveRefundAsync(id);
            return success ? Ok("Refund approved") : BadRequest("Refund approval failed");
        }

        [HttpPost("review/toggle/{id}")]
        public async Task<IActionResult> ToggleReviewVisibility(int id)
        {
            var success = await _adminService.ToggleReviewVisibilityAsync(id);
            return success ? Ok("Review visibility updated") : BadRequest("Update failed");
        }
    }
}
