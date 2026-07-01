namespace Carrixx.Contracts.Sales;

public sealed record SaleResponse(
    Guid Id,
    Guid VehicleId,
    string VehicleVIN,
    string VehicleBrand,
    string VehicleModel,
    Guid SalesPersonId,
    string SalesPersonName,
    Guid CustomerId,
    string CustomerName,
    decimal SalePrice,
    string Currency,
    DateTime SaleDate,
    string PaymentMethod,
    string? Notes,
    DateTime CreatedAt);

public sealed record SalesReportResponse(
    int TotalSales,
    decimal TotalRevenue,
    decimal AverageSalePrice,
    Dictionary<string, int> SalesByBrand,
    Dictionary<string, int> SalesByMonth,
    List<SaleResponse> RecentSales);