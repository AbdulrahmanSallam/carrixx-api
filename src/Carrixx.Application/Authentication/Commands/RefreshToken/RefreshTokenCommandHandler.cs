using Carrixx.Application.Common;
using Carrixx.Application.Common.Interfaces;
using Carrixx.Domain.Users;
using ErrorOr;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Carrixx.Application.Authentication.Commands.RefreshToken;

public sealed class RefreshTokenCommandHandler : BaseHandler, IRequestHandler<RefreshTokenCommand, ErrorOr<User>>
{
    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    private readonly UserManager<User> _userManager;

    public RefreshTokenCommandHandler(
        ICurrentUserService currentUserService,
        IJwtTokenGenerator jwtTokenGenerator,
        UserManager<User> userManager)
        : base(currentUserService)
    {
        _jwtTokenGenerator = jwtTokenGenerator;
        _userManager = userManager;
    }

    public async Task<ErrorOr<User>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var userId = _jwtTokenGenerator.ValidateToken(request.AccessToken);
        if (userId is null)
            return Error.Unauthorized("Auth.InvalidToken", "Invalid access token");

        var user = await _userManager.FindByIdAsync(userId.Value.ToString());
        if (user is null || user.RefreshToken != request.RefreshToken)
            return Error.Unauthorized("Auth.InvalidRefreshToken", "Invalid refresh token");

        if (user.RefreshTokenExpiryTime <= DateTime.UtcNow)
            return Error.Unauthorized("Auth.RefreshTokenExpired", "Refresh token has expired");

        return user;
    }
}