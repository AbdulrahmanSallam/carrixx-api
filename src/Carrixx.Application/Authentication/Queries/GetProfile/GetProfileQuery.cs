using Carrixx.Domain.Users;
using ErrorOr;
using MediatR;

namespace Carrixx.Application.Authentication.Queries.GetProfile;

public sealed record GetProfileQuery : IRequest<ErrorOr<User>>;
