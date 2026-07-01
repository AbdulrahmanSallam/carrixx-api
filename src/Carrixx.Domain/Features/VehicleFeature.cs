using Carrixx.Domain.Common;
using Carrixx.Domain.Vehicles;
using ErrorOr;
using Throw;

namespace Carrixx.Domain.Features;

public sealed class VehicleFeature : Entity
{
    public Guid VehicleId { get; private set; }
    public Guid FeatureId { get; private set; }
    public string? AdditionalInfo { get; private set; }

    public Vehicle Vehicle { get; private set; } = null!;
    public Feature Feature { get; private set; } = null!;

    private VehicleFeature() { }

    private VehicleFeature(Guid vehicleId, Guid featureId, string? additionalInfo)
    {
        VehicleId = vehicleId;
        FeatureId = featureId;
        AdditionalInfo = additionalInfo;
    }

    public static ErrorOr<VehicleFeature> Create(Guid vehicleId, Guid featureId, string? additionalInfo = null)
    {
        var errors = new List<Error>();

        if (vehicleId == Guid.Empty)
            errors.Add(Error.Validation("VehicleFeature.VehicleId", "Vehicle is required"));
        if (featureId == Guid.Empty)
            errors.Add(Error.Validation("VehicleFeature.FeatureId", "Feature is required"));
        if (additionalInfo?.Length > 500)
            errors.Add(Error.Validation("VehicleFeature.AdditionalInfo", "Additional info cannot exceed 500 characters"));

        if (errors.Any())
            return errors;

        return new VehicleFeature(vehicleId, featureId, additionalInfo?.Trim());
    }

    public static VehicleFeature CreateOrThrow(Guid vehicleId, Guid featureId, string? additionalInfo = null)
    {
        vehicleId.Throw().IfDefault();
        featureId.Throw().IfDefault();
        additionalInfo?.Throw().IfCountGreaterThan(500);

        return new VehicleFeature(vehicleId, featureId, additionalInfo?.Trim());
    }

    public void UpdateAdditionalInfo(string? additionalInfo)
    {
        if (additionalInfo?.Length > 500)
            throw new ArgumentException("Additional info cannot exceed 500 characters");
        AdditionalInfo = additionalInfo?.Trim();
        UpdateTimestamp();
    }
}