using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SDGESGPlatform.API.DTOs;
using SDGESGPlatform.API.Services;
using System.Security.Claims;

namespace SDGESGPlatform.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InvestmentController : ControllerBase
    {
        private readonly IInvestmentService _investmentService;

        public InvestmentController(IInvestmentService investmentService) =>
            _investmentService = investmentService;

        [HttpPost]
        //[Authorize(Roles = "User,Manager,Admin")]
        public async Task<IActionResult> Invest(CreateInvestmentDto dto)
        {
            var success = await _investmentService.CreateInvestmentAsync(dto);
            return success ? Ok("Investment successful") : BadRequest("Investment failed");
        }

        [HttpPost("refund")]
        //[Authorize(Roles = "User")]
        public async Task<IActionResult> RequestRefund(int investmentId)
        {
            var success = await _investmentService.RequestRefundAsync(investmentId);
            return success ? Ok("Refund requested") : BadRequest("Refund failed");
        }

        [HttpGet("my")]
        //[Authorize(Roles = "User")]
        public async Task<IActionResult> GetMyInvestments()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var investments = await _investmentService.GetUserInvestmentsAsync(userId);
            return Ok(investments);
        }

        [HttpGet("project/{projectId}")]
        //[Authorize(Roles = "Manager,Admin")]
        public async Task<IActionResult> GetInvestmentsByProject(int projectId)
        {
            var investments = await _investmentService.GetInvestmentsByProjectAsync(projectId);
            return Ok(investments);
        }

        [HttpGet("all")]
        //[Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllInvestments()
        {
            var investments = await _investmentService.GetAllInvestmentsAsync();
            return Ok(investments);
        }
    }
}
