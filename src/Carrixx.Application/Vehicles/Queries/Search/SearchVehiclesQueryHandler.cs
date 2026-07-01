using Carrixx.Application.Common;
using Carrixx.Application.Common.Interfaces;
using Carrixx.Domain.Vehicles;
using ErrorOr;
using MediatR;

namespace Carrixx.Application.Vehicles.Queries.Search;

public sealed class SearchVehiclesQueryHandler : BaseHandler, IRequestHandler<SearchVehiclesQuery, ErrorOr<List<Vehicle>>>
{
    private readonly IVehicleRepository _vehicleRepository;

    public SearchVehiclesQueryHandler(
        ICurrentUserService currentUserService,
        IVehicleRepository vehicleRepository)
        : base(currentUserService)
    {
        _vehicleRepository = vehicleRepository;
    }

    public async Task<ErrorOr<List<Vehicle>>> Handle(SearchVehiclesQuery request, CancellationToken cancellationToken)
    {
        return await _vehicleRepository.SearchAsync(
            request.SearchTerm, request.BrandId, request.ModelId,
            request.MinPrice, request.MaxPrice, request.MinYear, request.MaxYear,
            request.FuelType, request.Transmission, request.Status,
            request.SortBy, request.SortDescending,
            request.PageNumber, request.PageSize, cancellationToken);
    }
}