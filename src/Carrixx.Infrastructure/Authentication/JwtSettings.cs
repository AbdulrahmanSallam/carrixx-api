namespace Carrixx.Infrastructure.Authentication;

internal sealed class JwtSettings
{
    public string Secret { get; init; } = string.Empty;
    public string Issuer { get; init; } = string.Empty;
    public string Audience { get; init; } = string.Empty;
    public int AccessTokenExpirationInMinutes { get; init; } = 60;
    public int RefreshTokenExpirationInDays { get; init; } = 7;
}