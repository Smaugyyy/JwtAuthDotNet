using JwtAuthDotNet.Dtos;
using JwtAuthDotNet.Entities;
using JwtAuthDotNet.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace JwtAuthDotNet.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(IAuthService authService) : ControllerBase
    {
        [HttpPost("register")]
        public async Task<ActionResult<User>> Register(UserDto request)
        {
            var user = await authService.RegisterAsync(request);
            if (user == null)
            {
                return BadRequest("User already exists!");
            }
            return Ok(user);
        }

        /// <summary>
        /// Return a token
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("login")]        
        public async Task<ActionResult<TokenResponseDto>> Login(UserDto request)
        {
            var tokenResponse = await authService.LoginAsync(request);

            if (tokenResponse == null)
            {
                return BadRequest("Login failed");
            }

            return Ok(tokenResponse);
        }

        /// <summary>
        /// Return a token
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("refresh-token")]
        public async Task<ActionResult<TokenResponseDto>> RefreshToken(RefreshTokenRequestDto request)
        {
            var result = await authService.RefreshTokenAsync(request);

            if (result == null || result.RefreshToken is null || result.AccessToken is null)
            {
                return Unauthorized("Invalid Refresh token");
            }

            return Ok(result);
        }

        [HttpGet]
        [Authorize]
        public IActionResult AuthenticatedEndPoint()
        {
            return Ok("You are authenticated");
        }

        [HttpGet("admin-role")]
        [Authorize(Roles = "Admin")]
        public IActionResult AdminOnlyEndpoint()
        {
            return Ok("You are authenticated");
        }
    }
}
