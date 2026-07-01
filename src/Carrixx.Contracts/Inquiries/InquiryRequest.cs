namespace Carrixx.Contracts.Inquiries;

public sealed record CreateInquiryRequest(
    Guid? VehicleId,
    string CustomerName,
    string Email,
    string PhoneNumber,
    string Message);

public sealed record RespondToInquiryRequest(
    string Response);

public sealed record UpdateInquiryStatusRequest(
    string Status);