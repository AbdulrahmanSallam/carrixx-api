namespace Carrixx.Contracts.Authentication;

public sealed record LoginRequest(
    string Email,
    string Password);

public sealed record RegisterRequest(
    string FirstName,
    string LastName,
    string Email,
    string Password,
    string ConfirmPassword);

public sealed record RefreshTokenRequest(
    string AccessToken,
    string RefreshToken);

public sealed record ChangePasswordRequest(
    string CurrentPassword,
    string NewPassword,
    string ConfirmNewPassword);