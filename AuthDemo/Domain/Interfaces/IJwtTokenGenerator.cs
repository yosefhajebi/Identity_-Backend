using AuthDemo.Domain.Entities;

namespace AuthDemo.Domain.Interfaces
{
    public interface IJwtTokenGenerator
    {
        string GenerateAccessToken(User user);
        RefreshToken GenerateRefreshToken();
    }
}
