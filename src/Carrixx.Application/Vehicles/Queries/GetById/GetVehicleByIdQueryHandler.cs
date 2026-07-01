using Carrixx.Application.Common;
using Carrixx.Application.Common.Interfaces;
using Carrixx.Domain.Vehicles;
using ErrorOr;
using MediatR;

namespace Carrixx.Application.Vehicles.Queries.GetById;

public sealed class GetVehicleByIdQueryHandler : BaseHandler, IRequestHandler<GetVehicleByIdQuery, ErrorOr<Vehicle>>
{
    private readonly IVehicleRepository _vehicleRepository;

    public GetVehicleByIdQueryHandler(
        ICurrentUserService currentUserService,
        IVehicleRepository vehicleRepository)
        : base(currentUserService)
    {
        _vehicleRepository = vehicleRepository;
    }

    public async Task<ErrorOr<Vehicle>> Handle(GetVehicleByIdQuery request, CancellationToken cancellationToken)
    {
        var vehicle = await _vehicleRepository.GetByIdWithDetailsAsync(request.VehicleId, cancellationToken);
        if (vehicle is null)
            return Error.NotFound("Vehicle.NotFound", "Vehicle not found");

        return vehicle;
    }
}