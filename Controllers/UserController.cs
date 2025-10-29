using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using SDGESGPlatform.API.DTOs;
using SDGESGPlatform.API.Repositories;

namespace SDGESGPlatform.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    //[Authorize(Roles = "Admin,Manager")]
    public class UserController : ControllerBase
    {
        private readonly IUserRepository _userRepo;
        private readonly IMapper _mapper;

        public UserController(IUserRepository userRepo, IMapper mapper)
        {
            _userRepo = userRepo;
            _mapper = mapper;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetUser(int id)
        {
            var user = await _userRepo.GetByIdAsync(id);
            if (user == null) return NotFound("User not found");

            var dto = _mapper.Map<UserDto>(user);
            return Ok(dto);
        }

        [HttpGet("email/{email}")]
        public async Task<IActionResult> GetUserByEmail(string email)
        {
            var user = await _userRepo.GetByEmailAsync(email);
            if (user == null) return NotFound("User not found");

            var dto = _mapper.Map<UserDto>(user);
            return Ok(dto);
        }
    }
}
