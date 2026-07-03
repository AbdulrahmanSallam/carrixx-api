using Carrixx.Api.Mapping;
using Carrixx.Application.Authentication.Commands.ChangePassword;
using Carrixx.Application.Authentication.Commands.Login;
using Carrixx.Application.Authentication.Commands.RefreshToken;
using Carrixx.Application.Authentication.Commands.Register;
using Carrixx.Application.Authentication.Queries.GetProfile;
using Carrixx.Application.Common.Interfaces;
using Carrixx.Contracts.Authentication;
using Carrixx.Domain.Users;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Carrixx.Api.Controllers;

public class AuthController : ApiController
{
    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    private readonly UserManager<User> _userManager;

    public AuthController(
        ISender mediator,
        IJwtTokenGenerator jwtTokenGenerator,
        UserManager<User> userManager)
        : base(mediator)
    {
        _jwtTokenGenerator = jwtTokenGenerator;
        _userManager = userManager;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var command = new LoginCommand(request.Email, request.Password);
        var result = await Mediator.Send(command);

        if (result.IsError)
            return Problem(result.Errors);

        var user = result.Value;
        var accessToken = _jwtTokenGenerator.GenerateAccessToken(user);
        var (refreshToken, refreshTokenExpiry) = _jwtTokenGenerator.GenerateRefreshTokenWithExpiry();

        user.SetRefreshToken(refreshToken, refreshTokenExpiry);
        await _userManager.UpdateAsync(user);

        var response = user.MapToAuthResponse(
            accessToken,
            refreshToken,
            DateTime.UtcNow.AddHours(1),
            refreshTokenExpiry);

        return Ok(response);
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var command = new RegisterCommand(
            request.FirstName,
            request.LastName,
            request.Email,
            request.Password,
            request.ConfirmPassword);

        var result = await Mediator.Send(command);

        if (result.IsError)
            return Problem(result.Errors);

        var user = result.Value;
        var accessToken = _jwtTokenGenerator.GenerateAccessToken(user);
        var (refreshToken, refreshTokenExpiry) = _jwtTokenGenerator.GenerateRefreshTokenWithExpiry();

        user.SetRefreshToken(refreshToken, refreshTokenExpiry);
        await _userManager.UpdateAsync(user);

        var response = user.MapToAuthResponse(
            accessToken,
            refreshToken,
            DateTime.UtcNow.AddHours(1),
            refreshTokenExpiry);

        return Ok(response);
    }

    [HttpPost("refresh-token")]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest request)
    {
        var command = new RefreshTokenCommand(request.AccessToken, request.RefreshToken);
        var result = await Mediator.Send(command);

        if (result.IsError)
            return Problem(result.Errors);

        var user = result.Value;
        var accessToken = _jwtTokenGenerator.GenerateAccessToken(user);
        var (newRefreshToken, refreshTokenExpiry) = _jwtTokenGenerator.GenerateRefreshTokenWithExpiry();

        user.SetRefreshToken(newRefreshToken, refreshTokenExpiry);
        await _userManager.UpdateAsync(user);

        var response = user.MapToAuthResponse(
            accessToken,
            newRefreshToken,
            DateTime.UtcNow.AddHours(1),
            refreshTokenExpiry);

        return Ok(response);
    }

    [Authorize]
    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
    {
        var command = new ChangePasswordCommand(
            request.CurrentPassword,
            request.NewPassword,
            request.ConfirmNewPassword);

        var result = await Mediator.Send(command);

        return result.Match(
            _ => Ok(new { message = "Password changed successfully" }),
            errors => Problem(errors));
    }

    [Authorize]
    [HttpGet("profile")]
    public async Task<IActionResult> GetProfile()
    {
        var query = new GetProfileQuery();
        var result = await Mediator.Send(query);

        return result.Match(
            user => Ok(user.MapToProfileResponse()),
            errors => Problem(errors));
    }
}