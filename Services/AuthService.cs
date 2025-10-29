using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SDGESGPlatform.API.Data;
using SDGESGPlatform.API.DTOs;
using SDGESGPlatform.API.Helpers;
using SDGESGPlatform.API.Models;

namespace SDGESGPlatform.API.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;
        private readonly JwtService _jwt;

        public AuthService(AppDbContext context, JwtService jwt)
        {
            _context = context;
            _jwt = jwt;
        }

        public async Task<AuthResultDto> RegisterAsync(RegisterDto dto)
        {
            if (await _context.Users.AnyAsync(u => u.Email == dto.Email))
                return new AuthResultDto { Success = false, Message = "Email already exists" };

            var user = new User
            {
                Username = dto.Username,
                Email = dto.Email,
                PasswordHash = PasswordHasher.Hash(dto.Password),
                Role = "User",
                WalletBalance = 0
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var token = _jwt.GenerateToken(user);
            return new AuthResultDto { Success = true, Token = token };
        }

        public async Task<AuthResultDto> LoginAsync(LoginDto dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
            if (user == null || !PasswordHasher.Verify(dto.Password, user.PasswordHash))
                return new AuthResultDto { Success = false, Message = "Invalid credentials" };

            var token = _jwt.GenerateToken(user);
            return new AuthResultDto { Success = true, Token = token };
        }
    }
}
