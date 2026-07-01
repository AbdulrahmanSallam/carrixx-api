using ErrorOr;

namespace Carrixx.Domain.Vehicles;

public static class VehicleErrors
{
    public static readonly Error InvalidVin = Error.Validation(
        code: "Vehicle.InvalidVin",
        description: "VIN must be exactly 17 characters");

    public static readonly Error NotFound = Error.NotFound(
        code: "Vehicle.NotFound",
        description: "Vehicle not found");

    public static readonly Error AlreadySold = Error.Conflict(
        code: "Vehicle.AlreadySold",
        description: "Vehicle has already been sold");

    public static readonly Error InvalidPrice = Error.Validation(
        code: "Vehicle.InvalidPrice",
        description: "Invalid price");

    public static readonly Error InvalidMileage = Error.Validation(
        code: "Vehicle.InvalidMileage",
        description: "Mileage cannot be negative");

    public static readonly Error InvalidYear = Error.Validation(
        code: "Vehicle.InvalidYear",
        description: $"Year must be between 1886 and {DateTime.UtcNow.Year + 2}");

    public static readonly Error NotAvailable = Error.Conflict(
        code: "Vehicle.NotAvailable",
        description: "Vehicle is not available");
}