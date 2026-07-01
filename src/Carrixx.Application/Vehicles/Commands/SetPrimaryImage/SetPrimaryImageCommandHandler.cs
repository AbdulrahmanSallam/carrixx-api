using Carrixx.Application.Common;
using Carrixx.Application.Common.Authorization;
using Carrixx.Application.Common.Interfaces;
using Carrixx.Domain.Vehicles;
using ErrorOr;
using MediatR;

namespace Carrixx.Application.Vehicles.Commands.SetPrimaryImage;

public sealed class SetPrimaryImageCommandHandler : BaseHandler, IRequestHandler<SetPrimaryImageCommand, ErrorOr<VehicleImage>>
{
    private readonly IVehicleRepository _vehicleRepository;
    private readonly IUnitOfWork _unitOfWork;

    public SetPrimaryImageCommandHandler(
        ICurrentUserService currentUserService,
        IVehicleRepository vehicleRepository,
        IUnitOfWork unitOfWork)
        : base(currentUserService)
    {
        _vehicleRepository = vehicleRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<VehicleImage>> Handle(SetPrimaryImageCommand request, CancellationToken cancellationToken)
    {
        if (!IsAdmin() && !IsInventoryManager())
            return Error.Forbidden("Auth.Forbidden", "Not authorized");

        var vehicle = await _vehicleRepository.GetByIdAsync(request.VehicleId, cancellationToken);
        if (vehicle is null)
            return Error.NotFound("Vehicle.NotFound", "Vehicle not found");

        var image = vehicle.Images.FirstOrDefault(i => i.Id == request.ImageId);
        if (image is null)
            return Error.NotFound("VehicleImage.NotFound", "Image not found");

        // Remove primary from all other images
        foreach (var img in vehicle.Images.Where(i => i.IsPrimary))
        {
            img.GetType().GetProperty("IsPrimary")?.SetValue(img, false);
        }

        image.SetAsPrimary();
        _vehicleRepository.Update(vehicle);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return image;
    }
}