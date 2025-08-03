using AuthDemo.Application.DTOs;
using AuthDemo.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AuthDemo.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
        {
            var result = await _authService.LoginAsync(request);
            return Ok(result);
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromBody] string refreshToken)
        {
            var result = await _authService.RefreshTokenAsync(refreshToken);
            return Ok(result);
        }

        [HttpGet("protected")]
        [Microsoft.AspNetCore.Authorization.Authorize]
        public IActionResult Protected()
        {
            var username = User.FindFirst("Username")?.Value;
            return Ok($"سلام {username}، به بخش محافظت‌شده خوش آمدی!");
        }

        [HttpGet("admin")]
        [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin")]
        public IActionResult AdminOnly()
        {
            return Ok("فقط مدیران می‌تونن این قسمت رو ببینن 🚫");
        }
    }
}
