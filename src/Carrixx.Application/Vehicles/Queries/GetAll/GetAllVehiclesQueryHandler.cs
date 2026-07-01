using Carrixx.Application.Common;
using Carrixx.Application.Common.Interfaces;
using Carrixx.Domain.Vehicles;
using ErrorOr;
using MediatR;

namespace Carrixx.Application.Vehicles.Queries.GetAll;

public sealed class GetAllVehiclesQueryHandler : BaseHandler, IRequestHandler<GetAllVehiclesQuery, ErrorOr<List<Vehicle>>>
{
    private readonly IVehicleRepository _vehicleRepository;

    public GetAllVehiclesQueryHandler(
        ICurrentUserService currentUserService,
        IVehicleRepository vehicleRepository)
        : base(currentUserService)
    {
        _vehicleRepository = vehicleRepository;
    }

    public async Task<ErrorOr<List<Vehicle>>> Handle(GetAllVehiclesQuery request, CancellationToken cancellationToken)
    {
        return await _vehicleRepository.GetAllAsync(request.PageNumber, request.PageSize, cancellationToken);
    }
}