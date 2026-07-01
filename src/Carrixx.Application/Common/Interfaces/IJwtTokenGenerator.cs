using Carrixx.Domain.Users;

namespace Carrixx.Application.Common.Interfaces;

public interface IJwtTokenGenerator
{
    string GenerateAccessToken(User user);
    string GenerateRefreshToken();
    (string token, DateTime expiry) GenerateRefreshTokenWithExpiry();
    Guid? ValidateToken(string token);
}