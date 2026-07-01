namespace Carrixx.Contracts.Sales;

public sealed record CreateSaleRequest(
    Guid VehicleId,
    Guid CustomerId,
    decimal SalePrice,
    string Currency,
    string PaymentMethod,
    string? Notes);