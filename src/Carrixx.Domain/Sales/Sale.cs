using Carrixx.Domain.Common;
using Carrixx.Domain.Common.Events;
using Carrixx.Domain.Common.ValueObjects;
using Carrixx.Domain.Sales.Events;
using Carrixx.Domain.Users;
using Carrixx.Domain.Vehicles;
using ErrorOr;
using Throw;

namespace Carrixx.Domain.Sales;

public sealed class Sale : Entity
{
    public Guid VehicleId { get; private set; }
    public Guid SalesPersonId { get; private set; }
    public Guid CustomerId { get; private set; }
    public Price SalePrice { get; private set; }
    public DateTime SaleDate { get; private set; }
    public string PaymentMethod { get; private set; }
    public string? Notes { get; private set; }

    public Vehicle Vehicle { get; private set; } = null!;
    public User SalesPerson { get; private set; } = null!;
    public User Customer { get; private set; } = null!;

    private Sale() { }

    private Sale(
        Guid vehicleId,
        Guid salesPersonId,
        Guid customerId,
        Price salePrice,
        string paymentMethod,
        string? notes)
    {
        VehicleId = vehicleId;
        SalesPersonId = salesPersonId;
        CustomerId = customerId;
        SalePrice = salePrice;
        SaleDate = DateTime.UtcNow;
        PaymentMethod = paymentMethod;
        Notes = notes;
    }

    public static ErrorOr<Sale> Create(
        Guid vehicleId,
        Guid salesPersonId,
        Guid customerId,
        Price salePrice,
        string paymentMethod,
        string? notes = null)
    {
        var errors = new List<Error>();

        if (vehicleId == Guid.Empty)
            errors.Add(Error.Validation("Sale.VehicleId", "Vehicle is required"));
        if (salesPersonId == Guid.Empty)
            errors.Add(Error.Validation("Sale.SalesPersonId", "Sales person is required"));
        if (customerId == Guid.Empty)
            errors.Add(Error.Validation("Sale.CustomerId", "Customer is required"));
        if (string.IsNullOrWhiteSpace(paymentMethod))
            errors.Add(Error.Validation("Sale.PaymentMethod", "Payment method is required"));

        if (errors.Any())
            return errors;

        var sale = new Sale(vehicleId, salesPersonId, customerId, salePrice, paymentMethod.Trim(), notes?.Trim());
        sale.AddDomainEvent(new SaleCompletedEvent(sale.Id, vehicleId, customerId, salesPersonId, salePrice.Amount));
        return sale;
    }

    public static Sale CreateOrThrow(
        Guid vehicleId,
        Guid salesPersonId,
        Guid customerId,
        Price salePrice,
        string paymentMethod,
        string? notes = null)
    {
        vehicleId.Throw().IfDefault();
        salesPersonId.Throw().IfDefault();
        customerId.Throw().IfDefault();
        paymentMethod.ThrowIfNull().IfWhiteSpace();

        var sale = new Sale(vehicleId, salesPersonId, customerId, salePrice, paymentMethod.Trim(), notes?.Trim());
        sale.AddDomainEvent(new SaleCompletedEvent(sale.Id, vehicleId, customerId, salesPersonId, salePrice.Amount));
        return sale;
    }

    public void UpdateNotes(string notes)
    {
        Notes = notes?.Trim();
        UpdateTimestamp();
    }
}