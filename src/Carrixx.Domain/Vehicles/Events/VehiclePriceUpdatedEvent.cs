using Carrixx.Domain.Common;

namespace Carrixx.Domain.Vehicles.Events;

public sealed class VehiclePriceUpdatedEvent : DomainEvent
{
    public Guid VehicleId { get; }
    public decimal OldPrice { get; }
    public decimal NewPrice { get; }

    public VehiclePriceUpdatedEvent(Guid vehicleId, decimal oldPrice, decimal newPrice, Guid? userId = null)
        : base(userId)
    {
        VehicleId = vehicleId;
        OldPrice = oldPrice;
        NewPrice = newPrice;
    }
}