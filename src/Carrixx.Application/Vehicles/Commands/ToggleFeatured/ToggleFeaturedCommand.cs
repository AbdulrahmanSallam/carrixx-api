using Carrixx.Domain.Vehicles;
using ErrorOr;
using MediatR;

namespace Carrixx.Application.Vehicles.Commands.ToggleFeatured;

public sealed record ToggleFeaturedCommand(Guid VehicleId) : IRequest<ErrorOr<Vehicle>>;
