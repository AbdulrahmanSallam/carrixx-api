using Carrixx.Domain.Users;
using ErrorOr;
using MediatR;

namespace Carrixx.Application.Authentication.Commands.Login;

public sealed record LoginCommand(string Email, string Password) : IRequest<ErrorOr<User>>;