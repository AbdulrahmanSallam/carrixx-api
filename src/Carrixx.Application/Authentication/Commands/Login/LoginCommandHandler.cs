using Carrixx.Application.Common;
using Carrixx.Application.Common.Interfaces;
using Carrixx.Domain.Users;
using ErrorOr;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Carrixx.Application.Authentication.Commands.Login;

public sealed class LoginCommandHandler : BaseHandler, IRequestHandler<LoginCommand, ErrorOr<User>>
{
    private readonly SignInManager<User> _signInManager;
    private readonly UserManager<User> _userManager;

    public LoginCommandHandler(
        ICurrentUserService currentUserService,
        SignInManager<User> signInManager,
        UserManager<User> userManager)
        : base(currentUserService)
    {
        _signInManager = signInManager;
        _userManager = userManager;
    }

    public async Task<ErrorOr<User>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);

        if (user is null)
            return Error.Unauthorized("Auth.InvalidCredentials", "Invalid email or password");

        if (!user.IsActive)
            return Error.Forbidden("Auth.UserDeactivated", "User account is deactivated");

        var result = await _signInManager.CheckPasswordSignInAsync(user, request.Password, false);

        if (!result.Succeeded)
            return Error.Unauthorized("Auth.InvalidCredentials", "Invalid email or password");

        user.RecordLogin();
        await _userManager.UpdateAsync(user);

        return user;
    }
}