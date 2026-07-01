using ErrorOr;

namespace Carrixx.Domain.Sales;

public static class SaleErrors
{
    public static readonly Error NotFound = Error.NotFound(
        code: "Sale.NotFound",
        description: "Sale not found");

    public static readonly Error InvalidPrice = Error.Validation(
        code: "Sale.InvalidPrice",
        description: "Invalid sale price");

    public static readonly Error VehicleNotAvailable = Error.Conflict(
        code: "Sale.VehicleNotAvailable",
        description: "Vehicle is not available for sale");

    public static readonly Error InvalidPaymentMethod = Error.Validation(
        code: "Sale.InvalidPaymentMethod",
        description: "Payment method is required");
}