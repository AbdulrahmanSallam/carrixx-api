namespace Carrixx.Contracts.Authentication;

public sealed record AuthResponse(
    Guid UserId,
    string FirstName,
    string LastName,
    string Email,
    string Role,
    string AccessToken,
    string RefreshToken,
    DateTime AccessTokenExpiration,
    DateTime RefreshTokenExpiration);

public sealed record UserProfileResponse(
    Guid UserId,
    string FirstName,
    string LastName,
    string Email,
    string Role,
    bool IsActive,
    DateTime? LastLoginAt,
    string? ProfilePictureUrl,
    DateTime CreatedAt);