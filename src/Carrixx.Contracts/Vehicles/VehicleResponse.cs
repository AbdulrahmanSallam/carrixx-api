namespace Carrixx.Contracts.Vehicles;

public sealed record VehicleResponse(
    Guid Id,
    string VIN,
    Guid BrandId,
    string BrandName,
    Guid ModelId,
    string ModelName,
    int Year,
    decimal Price,
    string Currency,
    int Mileage,
    string Color,
    string FuelType,
    string Transmission,
    int EngineSize,
    int Horsepower,
    int Doors,
    int Seats,
    string? Description,
    string Status,
    bool IsFeatured,
    DateTime ListedDate,
    List<VehicleImageResponse> Images,
    List<VehicleFeatureResponse> Features,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

public sealed record VehicleImageResponse(
    Guid Id,
    string ImageUrl,
    string? Caption,
    int DisplayOrder,
    bool IsPrimary);

public sealed record VehicleFeatureResponse(
    Guid FeatureId,
    string FeatureName,
    string Category,
    string? AdditionalInfo);

public sealed record VehicleListResponse(
    Guid Id,
    string VIN,
    string BrandName,
    string ModelName,
    int Year,
    decimal Price,
    string Currency,
    int Mileage,
    string Color,
    string FuelType,
    string Transmission,
    string Status,
    bool IsFeatured,
    string? PrimaryImageUrl,
    DateTime ListedDate);