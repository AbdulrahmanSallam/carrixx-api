using Carrixx.Domain.Inquiries;
using ErrorOr;
using MediatR;

namespace Carrixx.Application.Inquiries.Commands.Respond;

public sealed record RespondToInquiryCommand(Guid InquiryId, string Response) : IRequest<ErrorOr<Inquiry>>;