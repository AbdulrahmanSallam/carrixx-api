using Carrixx.Domain.Features;
using ErrorOr;
using MediatR;

namespace Carrixx.Application.Features.Commands.Create;

public sealed record CreateFeatureCommand(
    string Name,
    string? Description,
    string Category) : IRequest<ErrorOr<Feature>>;