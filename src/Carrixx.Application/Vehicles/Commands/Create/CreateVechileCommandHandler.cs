using Carrixx.Domain.Vehicles;
using ErrorOr;
using MediatR;

namespace Carrixx.Application.Vehicles.Commands.Create;

public sealed record CreateVehicleCommand(
    string VIN,
    Guid BrandId,
    Guid ModelId,
    int Year,
    decimal Price,
    string Currency,
    int Mileage,
    string Color,
    string FuelType,
    string Transmission,
    int EngineSize,
    int Horsepower,
    int Doors,
    int Seats,
    string? Description,
    List<Guid>? FeatureIds) : IRequest<ErrorOr<Vehicle>>;