using Carrixx.Domain.Users;
using ErrorOr;
using MediatR;

namespace Carrixx.Application.Authentication.Commands.RefreshToken;

public sealed record RefreshTokenCommand(string AccessToken, string RefreshToken) : IRequest<ErrorOr<User>>;