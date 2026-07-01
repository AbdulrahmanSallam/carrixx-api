namespace Carrixx.Contracts.Brands;

public sealed record BrandResponse(
    Guid Id,
    string Name,
    string? LogoUrl,
    string? CountryOfOrigin,
    string? Description,
    bool IsActive,
    int ModelsCount,
    int VehiclesCount,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

public sealed record BrandListResponse(
    Guid Id,
    string Name,
    string? LogoUrl,
    string? CountryOfOrigin,
    bool IsActive,
    int ModelsCount);