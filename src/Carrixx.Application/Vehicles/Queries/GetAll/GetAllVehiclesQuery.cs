using Carrixx.Domain.Vehicles;
using ErrorOr;
using MediatR;

namespace Carrixx.Application.Vehicles.Queries.GetAll;

public sealed record GetAllVehiclesQuery(int PageNumber = 1, int PageSize = 10) : IRequest<ErrorOr<List<Vehicle>>>;
