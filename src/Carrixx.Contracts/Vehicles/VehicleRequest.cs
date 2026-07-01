using Carrixx.Contracts.Common;

namespace Carrixx.Contracts.Vehicles;

public sealed record CreateVehicleRequest(
    string VIN,
    Guid BrandId,
    Guid ModelId,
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
    List<Guid>? FeatureIds,
    List<CreateVehicleImageRequest>? Images);

public sealed record CreateVehicleImageRequest(
    string ImageUrl,
    string? Caption,
    int DisplayOrder,
    bool IsPrimary);

public sealed record UpdateVehicleRequest(
    decimal Price,
    string Currency,
    int Mileage,
    string Color,
    string? Description);

public sealed record UpdateVehicleStatusRequest(
    string Status);

public sealed record VehicleSearchRequest : PaginationRequest
{
    public Guid? BrandId { get; init; }
    public Guid? ModelId { get; init; }
    public decimal? MinPrice { get; init; }
    public decimal? MaxPrice { get; init; }
    public int? MinYear { get; init; }
    public int? MaxYear { get; init; }
    public int? MaxMileage { get; init; }
    public string? FuelType { get; init; }
    public string? Transmission { get; init; }
    public string? Color { get; init; }
    public string? Status { get; init; }
    public string? SortBy { get; init; }
    public bool SortDescending { get; init; }
    public string? SearchTerm { get; init; }
}