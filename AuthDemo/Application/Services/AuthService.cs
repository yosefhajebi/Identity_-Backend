using AuthDemo.Application.DTOs;
using AuthDemo.Application.Interfaces;
using AuthDemo.Domain.Entities;
using AuthDemo.Domain.Interfaces;
using System.Security.Cryptography;
using System.Text;

namespace AuthDemo.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;

        public AuthService(IUserRepository userRepository, IJwtTokenGenerator jwtTokenGenerator)
        {
            _userRepository = userRepository;
            _jwtTokenGenerator = jwtTokenGenerator;
        }

        public async Task<AuthResponseDto> LoginAsync(LoginRequestDto request)
        {
            var user = await _userRepository.GetByEmailAsync(request.Email);
            if (user == null || !VerifyPassword(request.Password, user.PasswordHash))
                throw new UnauthorizedAccessException("اطلاعات ورود نادرست است.");

            var accessToken = _jwtTokenGenerator.GenerateAccessToken(user);
            var refreshToken = _jwtTokenGenerator.GenerateRefreshToken();

            user.RefreshTokens.Add(refreshToken);
            await _userRepository.UpdateAsync(user);
            await _userRepository.SaveChangesAsync();

            return new AuthResponseDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken.Token,
                Username = user.Username,
                Role = user.Role
            };
        }

        public async Task<AuthResponseDto> RefreshTokenAsync(string token)
        {
            // پیاده‌سازی بررسی صحت رفرش‌توکن و تولید توکن جدید
            throw new NotImplementedException();
        }

        private bool VerifyPassword(string inputPassword, string storedHash)
        {
            // الگوریتم واقعی هش‌کردن رمز را در لایه جدا نگه دار
            return storedHash == Convert.ToBase64String(SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(inputPassword)));
        }
    }
}
