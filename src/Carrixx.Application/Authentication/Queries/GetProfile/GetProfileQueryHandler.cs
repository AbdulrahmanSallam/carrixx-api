using Carrixx.Application.Common;
using Carrixx.Application.Common.Interfaces;
using Carrixx.Domain.Users;
using ErrorOr;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Carrixx.Application.Authentication.Queries.GetProfile;

public sealed class GetProfileQueryHandler : BaseHandler, IRequestHandler<GetProfileQuery, ErrorOr<User>>
{
    private readonly UserManager<User> _userManager;

    public GetProfileQueryHandler(
        ICurrentUserService currentUserService,
        UserManager<User> userManager)
        : base(currentUserService)
    {
        _userManager = userManager;
    }

    public async Task<ErrorOr<User>> Handle(GetProfileQuery request, CancellationToken cancellationToken)
    {
        var userIdResult = GetCurrentUserId();
        if (userIdResult.IsError)
            return userIdResult.Errors;

        var user = await _userManager.FindByIdAsync(userIdResult.Value.ToString());
        if (user is null)
            return Error.NotFound("User.NotFound", "User not found");

        return user;
    }
}