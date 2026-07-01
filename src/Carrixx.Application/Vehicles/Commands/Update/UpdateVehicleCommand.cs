using Carrixx.Domain.Vehicles;
using ErrorOr;
using MediatR;

namespace Carrixx.Application.Vehicles.Commands.Update;

public sealed record UpdateVehicleCommand(
    Guid VehicleId,
    decimal Price,
    string Currency,
    int Mileage,
    string Color,
    string? Description) : IRequest<ErrorOr<Vehicle>>;
