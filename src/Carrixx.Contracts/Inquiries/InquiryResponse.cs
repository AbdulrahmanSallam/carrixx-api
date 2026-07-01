namespace Carrixx.Contracts.Inquiries;

public sealed record InquiryResponse(
    Guid Id,
    Guid? VehicleId,
    string? VehicleInfo,
    Guid? CustomerId,
    string CustomerName,
    string Email,
    string PhoneNumber,
    string Message,
    string Status,
    string? Response,
    DateTime? RespondedAt,
    DateTime CreatedAt);

public sealed record InquiryListResponse(
    Guid Id,
    string CustomerName,
    string Email,
    string Status,
    string? VehicleInfo,
    DateTime CreatedAt);