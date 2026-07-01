using Carrixx.Domain.Vehicles;
using ErrorOr;
using MediatR;

namespace Carrixx.Application.Vehicles.Commands.AddImage;

public sealed record AddVehicleImageCommand(
    Guid VehicleId,
    string ImageUrl,
    string? Caption,
    int DisplayOrder,
    bool IsPrimary) : IRequest<ErrorOr<VehicleImage>>;