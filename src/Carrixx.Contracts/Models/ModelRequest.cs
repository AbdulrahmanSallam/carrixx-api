namespace Carrixx.Contracts.Models;

public sealed record CreateModelRequest(
    string Name,
    int Year,
    Guid BrandId,
    string? BodyType);

public sealed record UpdateModelRequest(
    string Name,
    int Year,
    string? BodyType);