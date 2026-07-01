using ErrorOr;
using MediatR;

namespace Carrixx.Application.Vehicles.Commands.RemoveImage;

public sealed record RemoveVehicleImageCommand(Guid VehicleId, Guid ImageId) : IRequest<ErrorOr<Deleted>>;