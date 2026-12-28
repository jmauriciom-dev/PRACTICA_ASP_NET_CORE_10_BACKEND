using ECommerceApi.DTOs.UserDto;
using ECommerceApi.Services.Interfaces.User;
using ECommerceApi.Data;
using Microsoft.EntityFrameworkCore;
using ECommerceApi.Models;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.IdentityModel.Tokens.Jwt;

namespace ECommerceApi.Services.Auth
{
    public class AuthService : IAuthService
    {

        public readonly AppDbContext _context;
        public readonly IConfiguration _configuration;

        public AuthService(AppDbContext context, IConfiguration configuration) {
            _context = context;
            _configuration = configuration;
        }


        public async Task<AuthResponseDto?> LoginAsync(LoginDto dto)
        {
            var user = await _context.User.FirstOrDefaultAsync(e => e.Email == dto.Email);
            if (user == null) return null;

            var passwordValid = BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash);
            if (!passwordValid) return null;

            var token = GenerateJwtToken(user);
            return new AuthResponseDto
            {
                token = token,
                Email = user.Email,
                Role = user.Role
            };

        }

        private string GenerateJwtToken(User user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Email),
                new Claim(ClaimTypes.Role,user.Role)
            };

            var key = new SymmetricSecurityKey(
               Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
            var credentials = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256);
            var expiresInMinutes = Convert.ToDouble(
                _configuration["Jwt:ExpiresInMinutes"]);
            var token = new JwtSecurityToken(
                issuer : _configuration["Jwt: Issuer"],
                audience: _configuration["Jwt: Audience"],
                claims : claims,
                expires: DateTime.UtcNow.AddMinutes(expiresInMinutes),
                signingCredentials: credentials
                );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public async Task<AuthResponseDto?> RegistrarAsync(RegistrarUserDto dto)
        {

            var emailExists = await _context.User
                                .AnyAsync(e => e.Email == dto.Email);
            if (emailExists)
            {
                return null;
            }

            var user = new User
            {
                FullName = dto.FullName,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                Role = "User"
            };
            
            _context.User.Add(user);
            await _context.SaveChangesAsync();

            var token = GenerateJwtToken(user);
            return new AuthResponseDto
            {
                token = token,
                Email = user.Email,
                Role = user.Role,

            };
        }
    }
}
