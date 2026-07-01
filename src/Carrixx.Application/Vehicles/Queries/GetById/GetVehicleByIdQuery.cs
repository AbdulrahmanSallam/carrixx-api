using Carrixx.Domain.Vehicles;
using ErrorOr;
using MediatR;

namespace Carrixx.Application.Vehicles.Queries.GetById;

public sealed record GetVehicleByIdQuery(Guid VehicleId) : IRequest<ErrorOr<Vehicle>>;
