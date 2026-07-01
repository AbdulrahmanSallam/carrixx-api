using ErrorOr;
using MediatR;


using Carrixx.Application.Common;
using Carrixx.Application.Common.Interfaces;
using Microsoft.AspNetCore.Identity;
using Carrixx.Domain.Users;


namespace Carrixx.Application.Authentication.Commands.ChangePassword;

public sealed class ChangePasswordCommandHandler : BaseHandler, IRequestHandler<ChangePasswordCommand, ErrorOr<Success>>
{
    private readonly UserManager<User> _userManager;

    public ChangePasswordCommandHandler(
        ICurrentUserService currentUserService,
        UserManager<User> userManager)
        : base(currentUserService)
    {
        _userManager = userManager;
    }

    public async Task<ErrorOr<Success>> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
    {
        var userIdResult = GetCurrentUserId();
        if (userIdResult.IsError)
            return userIdResult.Errors;

        if (request.NewPassword != request.ConfirmNewPassword)
            return Error.Validation("Password", "New passwords do not match");

        var user = await _userManager.FindByIdAsync(userIdResult.Value.ToString());
        if (user is null)
            return Error.NotFound("User.NotFound", "User not found");

        var result = await _userManager.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);

        if (!result.Succeeded)
            return result.Errors.Select(e => Error.Validation(e.Code, e.Description)).ToList();

        return Result.Success;
    }
}