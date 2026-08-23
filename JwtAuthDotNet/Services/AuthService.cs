using JwtAuthDotNet.Data;
using JwtAuthDotNet.Dtos;
using JwtAuthDotNet.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace JwtAuthDotNet.Services
{
    public class AuthService(UserDbContext dbContext, IConfiguration configuration) : IAuthService
    {
        public async Task<TokenResponseDto?> LoginAsync(UserDto request)
        {
            var user = await dbContext.Users.FirstOrDefaultAsync(u => u.UserName == request.UserName);
            if (user == null)
            {
                return null;
            }
            if (new PasswordHasher<User>().VerifyHashedPassword(user, user.PasswordHash, request.Password) == PasswordVerificationResult.Failed)
            {
                return null;
            }
            TokenResponseDto response = await TokenResponse(user);

            return response;

        }

        public async Task<TokenResponseDto?> RefreshTokenAsync(RefreshTokenRequestDto request)
        {
            var user = await ValidateRefreshTokenAsync(request.UserId, request.RequestToken);
            if (user is null)
            {
                return null;
            }
            TokenResponseDto response = await TokenResponse(user);

            return response;
        }

        private async Task<User?> ValidateRefreshTokenAsync(int UserId, string refreshToken)
        {
            var user = await dbContext.Users.FindAsync(UserId);
            if (user is null || user.RefreshToken != refreshToken || user.RefreshTokenExpiryTime > DateTime.Now)
            {
                return null;
            }

            return user;
        }

        private async Task<TokenResponseDto> TokenResponse(User user)
        {
            return new TokenResponseDto
            {
                AccessToken = CreateToken(user),
                RefreshToken = await GenerateAndRefreshTokenAsync(user)
            };
        }

        private async Task<string> GenerateAndRefreshTokenAsync(User user)
        {
            var refreshToken= GenerateRefreshToken();
            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiryTime = DateTime.Now.AddDays(7);
            await dbContext.SaveChangesAsync();
            return refreshToken;
        }

        private string GenerateRefreshToken()
        {
            var randomNumber = new byte[32];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomNumber);
                return Convert.ToBase64String(randomNumber);
            }
        }
        private string CreateToken(User user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name,user.UserName),
                new Claim(ClaimTypes.NameIdentifier,user.Id.ToString()),
                new Claim(ClaimTypes.Role,user.Role)  ,
                
            };
            SymmetricSecurityKey key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration.GetValue<string>("AppSettings:Token")!));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512);

            var tokenDescriptor = new JwtSecurityToken(
                issuer: configuration.GetValue<string>("AppSettings:Issuer"),
                audience: configuration.GetValue<string>("AppSettings:Audience"),
                claims: claims,
                signingCredentials: creds,
                expires: DateTime.Now.AddDays(1));

            return new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);
        }

        public async Task<User?> RegisterAsync(UserDto request)
        {
            if (await dbContext.Users.AnyAsync(u => u.UserName == request.UserName))
            {
                return null;
            }

            User user = new User(); 
            var hashedPwd = new PasswordHasher<User>().HashPassword(user, request.Password);
            
            user.PasswordHash = hashedPwd;
            user.UserName = request.UserName;

            dbContext.Users.Add(user);
            await dbContext.SaveChangesAsync();

            return user;
        }

       
    }
}
