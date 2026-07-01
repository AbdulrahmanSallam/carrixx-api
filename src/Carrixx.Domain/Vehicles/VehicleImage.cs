using Carrixx.Domain.Common;
using ErrorOr;
using Throw;

namespace Carrixx.Domain.Vehicles;

public sealed class VehicleImage : Entity
{
    public Guid VehicleId { get; private set; }
    public string ImageUrl { get; private set; }
    public string? Caption { get; private set; }
    public int DisplayOrder { get; private set; }
    public bool IsPrimary { get; private set; }

    public Vehicle Vehicle { get; private set; } = null!;

    private VehicleImage() { }

    private VehicleImage(Guid vehicleId, string imageUrl, string? caption, int displayOrder, bool isPrimary)
    {
        VehicleId = vehicleId;
        ImageUrl = imageUrl;
        Caption = caption;
        DisplayOrder = displayOrder;
        IsPrimary = isPrimary;
    }

    public static ErrorOr<VehicleImage> Create(Guid vehicleId, string imageUrl, string? caption = null, int displayOrder = 0, bool isPrimary = false)
    {
        var errors = new List<Error>();

        if (vehicleId == Guid.Empty)
            errors.Add(Error.Validation("VehicleImage.VehicleId", "Vehicle is required"));
        if (string.IsNullOrWhiteSpace(imageUrl))
            errors.Add(Error.Validation("VehicleImage.ImageUrl", "Image URL is required"));
        if (displayOrder < 0)
            errors.Add(Error.Validation("VehicleImage.DisplayOrder", "Display order cannot be negative"));

        if (errors.Any())
            return errors;

        return new VehicleImage(vehicleId, imageUrl.Trim(), caption?.Trim(), displayOrder, isPrimary);
    }

    public static VehicleImage CreateOrThrow(Guid vehicleId, string imageUrl, string? caption = null, int displayOrder = 0, bool isPrimary = false)
    {
        vehicleId.Throw().IfDefault();
        imageUrl.ThrowIfNull().IfWhiteSpace();
        displayOrder.Throw().IfLessThan(0);

        return new VehicleImage(vehicleId, imageUrl.Trim(), caption?.Trim(), displayOrder, isPrimary);
    }

    public void SetAsPrimary()
    {
        IsPrimary = true;
        UpdateTimestamp();
    }

    public void UpdateOrder(int newOrder)
    {
        newOrder.Throw().IfLessThan(0);
        DisplayOrder = newOrder;
        UpdateTimestamp();
    }
}