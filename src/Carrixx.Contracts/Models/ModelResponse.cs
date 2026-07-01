namespace Carrixx.Contracts.Models;

public sealed record ModelResponse(
    Guid Id,
    string Name,
    int Year,
    Guid BrandId,
    string BrandName,
    string? BodyType,
    bool IsActive,
    int VehiclesCount,
    DateTime CreatedAt,
    DateTime? UpdatedAt);