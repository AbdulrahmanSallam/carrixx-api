using Carrixx.Domain.Vehicles;
using ErrorOr;
using MediatR;

namespace Carrixx.Application.Vehicles.Queries.Search;

public sealed record SearchVehiclesQuery(
    string? SearchTerm = null,
    Guid? BrandId = null,
    Guid? ModelId = null,
    decimal? MinPrice = null,
    decimal? MaxPrice = null,
    int? MinYear = null,
    int? MaxYear = null,
    string? FuelType = null,
    string? Transmission = null,
    string? Status = null,
    string? SortBy = null,
    bool SortDescending = false,
    int PageNumber = 1,
    int PageSize = 10) : IRequest<ErrorOr<List<Vehicle>>>;