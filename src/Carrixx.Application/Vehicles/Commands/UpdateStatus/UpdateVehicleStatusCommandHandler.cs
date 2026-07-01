using Carrixx.Application.Common;
using Carrixx.Application.Common.Interfaces;
using Carrixx.Domain.Enums;
using Carrixx.Domain.Vehicles;
using ErrorOr;
using MediatR;

namespace Carrixx.Application.Vehicles.Commands.UpdateStatus;

public sealed class UpdateVehicleStatusCommandHandler : BaseHandler, IRequestHandler<UpdateVehicleStatusCommand, ErrorOr<Vehicle>>
{
    private readonly IVehicleRepository _vehicleRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateVehicleStatusCommandHandler(
        ICurrentUserService currentUserService,
        IVehicleRepository vehicleRepository,
        IUnitOfWork unitOfWork)
        : base(currentUserService)
    {
        _vehicleRepository = vehicleRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Vehicle>> Handle(UpdateVehicleStatusCommand request, CancellationToken cancellationToken)
    {
        if (!IsAdmin() && !IsInventoryManager() && !IsSalesManager())
            return Error.Forbidden("Auth.Forbidden", "Not authorized to change vehicle status");

        var vehicle = await _vehicleRepository.GetByIdAsync(request.VehicleId, cancellationToken);
        if (vehicle is null)
            return Error.NotFound("Vehicle.NotFound", "Vehicle not found");

        if (!VehicleStatus.TryFromName(request.Status, out var newStatus))
            return Error.Validation("Vehicle.Status", "Invalid vehicle status");

        var updateResult = vehicle.UpdateStatus(newStatus);
        if (updateResult.IsError)
            return updateResult.Errors;

        _vehicleRepository.Update(vehicle);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return vehicle;
    }
}