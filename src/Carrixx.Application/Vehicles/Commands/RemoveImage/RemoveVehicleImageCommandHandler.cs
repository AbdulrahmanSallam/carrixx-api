using Carrixx.Application.Common;
using Carrixx.Application.Common.Interfaces;
using ErrorOr;
using MediatR;

namespace Carrixx.Application.Vehicles.Commands.RemoveImage;

public sealed class RemoveVehicleImageCommandHandler : BaseHandler, IRequestHandler<RemoveVehicleImageCommand, ErrorOr<Deleted>>
{
    private readonly IVehicleRepository _vehicleRepository;
    private readonly IUnitOfWork _unitOfWork;

    public RemoveVehicleImageCommandHandler(
        ICurrentUserService currentUserService,
        IVehicleRepository vehicleRepository,
        IUnitOfWork unitOfWork)
        : base(currentUserService)
    {
        _vehicleRepository = vehicleRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Deleted>> Handle(RemoveVehicleImageCommand request, CancellationToken cancellationToken)
    {
        if (!IsAdmin() && !IsInventoryManager())
            return Error.Forbidden("Auth.Forbidden", "Only admins and inventory managers can remove vehicle images");

        var vehicle = await _vehicleRepository.GetByIdAsync(request.VehicleId, cancellationToken);
        if (vehicle is null)
            return Error.NotFound("Vehicle.NotFound", "Vehicle not found");

        var image = vehicle.Images.FirstOrDefault(i => i.Id == request.ImageId);
        if (image is null)
            return Error.NotFound("VehicleImage.NotFound", "Image not found");

        vehicle.Images.ToList().Remove(image);
        _vehicleRepository.Update(vehicle);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Deleted;
    }
}