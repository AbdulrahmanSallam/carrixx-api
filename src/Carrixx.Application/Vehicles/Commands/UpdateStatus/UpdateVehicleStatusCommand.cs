using Carrixx.Domain.Vehicles;
using ErrorOr;
using MediatR;

namespace Carrixx.Application.Vehicles.Commands.UpdateStatus;

public sealed record UpdateVehicleStatusCommand(Guid VehicleId, string Status) : IRequest<ErrorOr<Vehicle>>;
