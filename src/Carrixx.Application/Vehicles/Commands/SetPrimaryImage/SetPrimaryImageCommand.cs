using Carrixx.Domain.Vehicles;
using ErrorOr;
using MediatR;

namespace Carrixx.Application.Vehicles.Commands.SetPrimaryImage;

public sealed record SetPrimaryImageCommand(Guid VehicleId, Guid ImageId) : IRequest<ErrorOr<VehicleImage>>;