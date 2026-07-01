using Carrixx.Domain.Users;
using ErrorOr;
using MediatR;

namespace Carrixx.Application.Authentication.Commands.Register;

public sealed record RegisterCommand(
    string FirstName,
    string LastName,
    string Email,
    string Password,
    string ConfirmPassword) : IRequest<ErrorOr<User>>;