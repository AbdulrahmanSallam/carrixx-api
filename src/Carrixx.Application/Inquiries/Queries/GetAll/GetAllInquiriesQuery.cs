using Carrixx.Domain.Inquiries;
using ErrorOr;
using MediatR;

namespace Carrixx.Application.Inquiries.Queries.GetAll;

public sealed record GetAllInquiriesQuery(int PageNumber = 1, int PageSize = 10) : IRequest<ErrorOr<List<Inquiry>>>;