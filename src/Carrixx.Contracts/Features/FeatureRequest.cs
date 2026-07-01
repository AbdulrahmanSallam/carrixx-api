namespace Carrixx.Contracts.Features;

public sealed record CreateFeatureRequest(
    string Name,
    string? Description,
    string Category);

public sealed record UpdateFeatureRequest(
    string Name,
    string? Description,
    string Category);