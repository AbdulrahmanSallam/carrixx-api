using Carrixx.Application.Common;
using Carrixx.Application.Common.Interfaces;
using Carrixx.Domain.Enums;
using Carrixx.Domain.Users;
using ErrorOr;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Carrixx.Application.Authentication.Commands.Register;

public sealed class RegisterCommandHandler : BaseHandler, IRequestHandler<RegisterCommand, ErrorOr<User>>
{
    private readonly UserManager<User> _userManager;

    public RegisterCommandHandler(
        ICurrentUserService currentUserService,
        UserManager<User> userManager)
        : base(currentUserService)
    {
        _userManager = userManager;
    }

    public async Task<ErrorOr<User>> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        if (request.Password != request.ConfirmPassword)
            return Error.Validation("Password", "Passwords do not match");

        var existingUser = await _userManager.FindByEmailAsync(request.Email);
        if (existingUser is not null)
            return Error.Conflict("Auth.UserExists", "User with this email already exists");

        // Create user without password hash (Identity handles it)
        var userResult = User.Create(
            request.FirstName,
            request.LastName,
            request.Email,
            UserRole.Customer);

        if (userResult.IsError)
            return userResult.Errors;

        var user = userResult.Value;

        // Identity will hash the password
        var identityResult = await _userManager.CreateAsync(user, request.Password);

        if (!identityResult.Succeeded)
            return identityResult.Errors.Select(e => Error.Validation(e.Code, e.Description)).ToList();

        await _userManager.AddToRoleAsync(user, UserRole.Customer.Name);

        return user;
    }
}