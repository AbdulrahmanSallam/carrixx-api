using ErrorOr;
using MediatR;

namespace Carrixx.Application.Vehicles.Commands.Delete;

public sealed record DeleteVehicleCommand(Guid VehicleId) : IRequest<ErrorOr<Deleted>>;
