using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using SmartTask.Domain.Entities;
using SmartTask.Infrastructure.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BCrypt.Net;

namespace SmartTask.Application.Services
{
    public class AuthService
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _config;

        public AuthService(AppDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        // ---------------- REGISTER ----------------
        public async Task<string> Register(string username, string password)
        {
            var exists = await _context.Users.AnyAsync(x => x.Username == username);
            if (exists) return "User exists";

            var user = new AppUser
            {
                Username = username,
                Password = BCrypt.Net.BCrypt.HashPassword(password),
                Role = "User"
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return "Registered";
        }

        // ---------------- LOGIN ----------------
        public async Task<string?> Login(string username, string password)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(x => x.Username == username);

            if (user == null) return null;

            bool isValid = BCrypt.Net.BCrypt.Verify(password, user.Password);

            if (!isValid) return null;

            return GenerateJwt(user);
        }

        // ---------------- JWT ----------------
        private string GenerateJwt(AppUser user)
        {
            var keyString = _config["Jwt:Key"] ?? "default_secret_key_123456789";

            var claims = new[]
            {
                new Claim("UserId", user.Id.ToString()),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(keyString)
            );

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.Now.AddHours(2),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}