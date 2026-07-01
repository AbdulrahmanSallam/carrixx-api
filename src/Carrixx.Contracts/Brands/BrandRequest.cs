namespace Carrixx.Contracts.Brands;

public sealed record CreateBrandRequest(
    string Name,
    string? LogoUrl,
    string? CountryOfOrigin,
    string? Description);

public sealed record UpdateBrandRequest(
    string Name,
    string? LogoUrl,
    string? CountryOfOrigin,
    string? Description);