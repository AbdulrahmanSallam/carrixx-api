namespace Carrixx.Contracts.Features;

public sealed record FeatureResponse(
    Guid Id,
    string Name,
    string? Description,
    string Category,
    bool IsActive,
    int VehiclesCount,
    DateTime CreatedAt,
    DateTime? UpdatedAt);