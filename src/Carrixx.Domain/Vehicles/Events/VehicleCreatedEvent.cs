using Carrixx.Domain.Common;

namespace Carrixx.Domain.Vehicles.Events;

public sealed class VehicleCreatedEvent : DomainEvent
{
    public Guid VehicleId { get; }
    public string VIN { get; }
    public decimal Price { get; }
    public Guid BrandId { get; }
    public Guid ModelId { get; }

    public VehicleCreatedEvent(Guid vehicleId, string vin, decimal price, Guid brandId, Guid modelId, Guid? userId = null)
        : base(userId)
    {
        VehicleId = vehicleId;
        VIN = vin;
        Price = price;
        BrandId = brandId;
        ModelId = modelId;
    }
}