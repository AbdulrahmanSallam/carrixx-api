using Carrixx.Domain.Common;

namespace Carrixx.Domain.Vehicles.Events;

public sealed class VehicleSoldEvent : DomainEvent
{
    public Guid VehicleId { get; }
    public Guid SaleId { get; }
    public decimal SalePrice { get; }
    public Guid CustomerId { get; }

    public VehicleSoldEvent(Guid vehicleId, Guid saleId, decimal salePrice, Guid customerId, Guid? userId = null)
        : base(userId)
    {
        VehicleId = vehicleId;
        SaleId = saleId;
        SalePrice = salePrice;
        CustomerId = customerId;
    }
}