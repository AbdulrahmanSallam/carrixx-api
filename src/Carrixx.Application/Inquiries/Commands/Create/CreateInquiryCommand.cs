using Carrixx.Domain.Inquiries;
using ErrorOr;
using MediatR;

namespace Carrixx.Application.Inquiries.Commands.Create;

public sealed record CreateInquiryCommand(
    Guid? VehicleId,
    string CustomerName,
    string Email,
    string PhoneNumber,
    string Message) : IRequest<ErrorOr<Inquiry>>;