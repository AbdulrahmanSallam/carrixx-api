using Carrixx.Application.Common;
using Carrixx.Application.Common.Interfaces;
using Carrixx.Domain.Vehicles;
using ErrorOr;
using MediatR;

namespace Carrixx.Application.Vehicles.Commands.ToggleFeatured;

public sealed class ToggleFeaturedCommandHandler : BaseHandler, IRequestHandler<ToggleFeaturedCommand, ErrorOr<Vehicle>>
{
    private readonly IVehicleRepository _vehicleRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ToggleFeaturedCommandHandler(
        ICurrentUserService currentUserService,
        IVehicleRepository vehicleRepository,
        IUnitOfWork unitOfWork)
        : base(currentUserService)
    {
        _vehicleRepository = vehicleRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Vehicle>> Handle(ToggleFeaturedCommand request, CancellationToken cancellationToken)
    {
        if (!IsAdmin() && !IsSalesManager())
            return Error.Forbidden("Auth.Forbidden", "Not authorized to toggle featured");

        var vehicle = await _vehicleRepository.GetByIdAsync(request.VehicleId, cancellationToken);
        if (vehicle is null)
            return Error.NotFound("Vehicle.NotFound", "Vehicle not found");

        if (vehicle.IsFeatured)
            vehicle.UnmarkAsFeatured();
        else
            vehicle.MarkAsFeatured();

        _vehicleRepository.Update(vehicle);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return vehicle;
    }
}