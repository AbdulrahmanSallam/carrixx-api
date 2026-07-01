using Carrixx.Domain.Features;
using ErrorOr;
using MediatR;

namespace Carrixx.Application.Features.Commands.Update;

public sealed record UpdateFeatureCommand(
    Guid FeatureId,
    string Name,
    string? Description,
    string Category) : IRequest<ErrorOr<Feature>>;