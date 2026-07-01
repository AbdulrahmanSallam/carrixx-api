using Carrixx.Application.Common;
using Carrixx.Application.Common.Authorization;
using Carrixx.Application.Common.Interfaces;
using Carrixx.Domain.Vehicles;
using ErrorOr;
using MediatR;

namespace Carrixx.Application.Vehicles.Commands.AddImage;

public sealed class AddVehicleImageCommandHandler : BaseHandler, IRequestHandler<AddVehicleImageCommand, ErrorOr<VehicleImage>>
{
    private readonly IVehicleRepository _vehicleRepository;
    private readonly IUnitOfWork _unitOfWork;

    public AddVehicleImageCommandHandler(
        ICurrentUserService currentUserService,
        IVehicleRepository vehicleRepository,
        IUnitOfWork unitOfWork)
        : base(currentUserService)
    {
        _vehicleRepository = vehicleRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<VehicleImage>> Handle(AddVehicleImageCommand request, CancellationToken cancellationToken)
    {
        if (!IsAdmin() && !IsInventoryManager())
            return Error.Forbidden("Auth.Forbidden", "Only admins and inventory managers can add vehicle images");

        var vehicle = await _vehicleRepository.GetByIdAsync(request.VehicleId, cancellationToken);
        if (vehicle is null)
            return Error.NotFound("Vehicle.NotFound", "Vehicle not found");

        var imageResult = VehicleImage.Create(
            request.VehicleId,
            request.ImageUrl,
            request.Caption,
            request.DisplayOrder,
            request.IsPrimary);

        if (imageResult.IsError)
            return imageResult.Errors;

        vehicle.AddImage(imageResult.Value);
        _vehicleRepository.Update(vehicle);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return imageResult.Value;
    }
}