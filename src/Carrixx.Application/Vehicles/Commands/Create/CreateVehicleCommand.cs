using Carrixx.Application.Common;
using Carrixx.Application.Common.Authorization;
using Carrixx.Application.Common.Interfaces;
using Carrixx.Domain.Common.ValueObjects;
using Carrixx.Domain.Enums;
using Carrixx.Domain.Vehicles;
using ErrorOr;
using MediatR;

namespace Carrixx.Application.Vehicles.Commands.Create;

public sealed class CreateVehicleCommandHandler : BaseHandler, IRequestHandler<CreateVehicleCommand, ErrorOr<Vehicle>>
{
    private readonly IVehicleRepository _vehicleRepository;
    private readonly IBrandRepository _brandRepository;
    private readonly IModelRepository _modelRepository;
    private readonly IFeatureRepository _featureRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateVehicleCommandHandler(
        ICurrentUserService currentUserService,
        IVehicleRepository vehicleRepository,
        IBrandRepository brandRepository,
        IModelRepository modelRepository,
        IFeatureRepository featureRepository,
        IUnitOfWork unitOfWork)
        : base(currentUserService)
    {
        _vehicleRepository = vehicleRepository;
        _brandRepository = brandRepository;
        _modelRepository = modelRepository;
        _featureRepository = featureRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Vehicle>> Handle(CreateVehicleCommand request, CancellationToken cancellationToken)
    {
        if (!IsAdmin() && !IsInventoryManager())
            return Error.Forbidden("Auth.Forbidden", "Only admins and inventory managers can create vehicles");

        var existingVin = await _vehicleRepository.ExistsByVinAsync(request.VIN, cancellationToken);
        if (existingVin)
            return Error.Conflict("Vehicle.VINExists", "Vehicle with this VIN already exists");

        var brand = await _brandRepository.GetByIdAsync(request.BrandId, cancellationToken);
        if (brand is null)
            return Error.NotFound("Brand.NotFound", "Brand not found");

        var modelExists = await _modelRepository.ExistsAsync(request.ModelId, request.BrandId, cancellationToken);
        if (!modelExists)
            return Error.NotFound("Model.NotFound", "Model not found");

        var priceResult = Price.Create(request.Price, request.Currency);
        if (priceResult.IsError)
            return priceResult.Errors;

        if (!FuelType.TryFromName(request.FuelType, out var fuelType))
            return Error.Validation("Vehicle.FuelType", "Invalid fuel type");

        if (!TransmissionType.TryFromName(request.Transmission, out var transmission))
            return Error.Validation("Vehicle.Transmission", "Invalid transmission type");

        var vehicleResult = Vehicle.Create(
            request.VIN, request.BrandId, request.ModelId, request.Year,
            priceResult.Value, request.Mileage, request.Color, fuelType,
            transmission, request.EngineSize, request.Horsepower,
            request.Doors, request.Seats, request.Description);

        if (vehicleResult.IsError)
            return vehicleResult.Errors;

        var vehicle = vehicleResult.Value;

        if (request.FeatureIds?.Any() == true)
        {
            var features = await _featureRepository.GetByIdsAsync(request.FeatureIds, cancellationToken);
            foreach (var feature in features)
            {
                var addFeatureResult = vehicle.AddFeature(feature);
                if (addFeatureResult.IsError)
                    return addFeatureResult.Errors;
            }
        }

        _vehicleRepository.Add(vehicle);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await _vehicleRepository.GetByIdWithDetailsAsync(vehicle.Id, cancellationToken) ?? vehicle;
    }
}