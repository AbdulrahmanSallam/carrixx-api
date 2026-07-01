using Carrixx.Domain.Common;

namespace Carrixx.Domain.Sales.Events;

public sealed class SaleCompletedEvent : DomainEvent
{
    public Guid SaleId { get; }
    public Guid VehicleId { get; }
    public Guid CustomerId { get; }
    public Guid SalesPersonId { get; }
    public decimal SalePrice { get; }

    public SaleCompletedEvent(
        Guid saleId,
        Guid vehicleId,
        Guid customerId,
        Guid salesPersonId,
        decimal salePrice,
        Guid? userId = null)
        : base(userId)
    {
        SaleId = saleId;
        VehicleId = vehicleId;
        CustomerId = customerId;
        SalesPersonId = salesPersonId;
        SalePrice = salePrice;
    }
}