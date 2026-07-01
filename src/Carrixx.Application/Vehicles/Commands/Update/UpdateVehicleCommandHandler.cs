using Carrixx.Application.Common;
using Carrixx.Application.Common.Interfaces;
using Carrixx.Domain.Common.ValueObjects;
using Carrixx.Domain.Vehicles;
using ErrorOr;
using MediatR;

namespace Carrixx.Application.Vehicles.Commands.Update;

public sealed class UpdateVehicleCommandHandler : BaseHandler, IRequestHandler<UpdateVehicleCommand, ErrorOr<Vehicle>>
{
    private readonly IVehicleRepository _vehicleRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateVehicleCommandHandler(
        ICurrentUserService currentUserService,
        IVehicleRepository vehicleRepository,
        IUnitOfWork unitOfWork)
        : base(currentUserService)
    {
        _vehicleRepository = vehicleRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Vehicle>> Handle(UpdateVehicleCommand request, CancellationToken cancellationToken)
    {
        if (!IsAdmin() && !IsInventoryManager())
            return Error.Forbidden("Auth.Forbidden", "Only admins and inventory managers can update vehicles");

        var vehicle = await _vehicleRepository.GetByIdAsync(request.VehicleId, cancellationToken);
        if (vehicle is null)
            return Error.NotFound("Vehicle.NotFound", "Vehicle not found");

        var priceResult = Price.Create(request.Price, request.Currency);
        if (priceResult.IsError)
            return priceResult.Errors;

        var updateResult = vehicle.UpdateDetails(priceResult.Value, request.Mileage, request.Color, request.Description);
        if (updateResult.IsError)
            return updateResult.Errors;

        _vehicleRepository.Update(vehicle);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return vehicle;
    }
}