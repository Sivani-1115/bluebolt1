using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SDGESGPlatform.API.DTOs;
using SDGESGPlatform.API.Services;

namespace SDGESGPlatform.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReviewController : ControllerBase
    {
        private readonly IReviewService _reviewService;

        public ReviewController(IReviewService reviewService) => _reviewService = reviewService;

        [HttpPost]
        //[Authorize(Roles = "User")]
        public async Task<IActionResult> Submit(ReviewDto dto)
        {
            var success = await _reviewService.SubmitReviewAsync(dto);
            return success ? Ok("Review submitted") : BadRequest("Review failed");
        }

        //[Authorize(Roles = "Manager")]
        [HttpGet("project/{projectId}")]
        public async Task<IActionResult> GetByProject(int projectId)
        {
            var reviews = await _reviewService.GetReviewsByProjectAsync(projectId);
            return Ok(reviews);
        }
    }
}
