using Carrixx.Application.Common;
using Carrixx.Application.Common.Interfaces;
using ErrorOr;
using MediatR;

namespace Carrixx.Application.Vehicles.Commands.Delete;

public sealed class DeleteVehicleCommandHandler : BaseHandler, IRequestHandler<DeleteVehicleCommand, ErrorOr<Deleted>>
{
    private readonly IVehicleRepository _vehicleRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteVehicleCommandHandler(
        ICurrentUserService currentUserService,
        IVehicleRepository vehicleRepository,
        IUnitOfWork unitOfWork)
        : base(currentUserService)
    {
        _vehicleRepository = vehicleRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Deleted>> Handle(DeleteVehicleCommand request, CancellationToken cancellationToken)
    {
        if (!IsAdmin())
            return Error.Forbidden("Auth.Forbidden", "Only admins can delete vehicles");

        var vehicle = await _vehicleRepository.GetByIdAsync(request.VehicleId, cancellationToken);
        if (vehicle is null)
            return Error.NotFound("Vehicle.NotFound", "Vehicle not found");

        var deleteResult = vehicle.MarkAsDeleted();
        if (deleteResult.IsError)
            return deleteResult.Errors;

        _vehicleRepository.Update(vehicle);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Deleted;
    }
}