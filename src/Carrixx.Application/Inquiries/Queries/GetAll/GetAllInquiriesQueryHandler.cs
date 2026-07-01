using Carrixx.Application.Common;
using Carrixx.Application.Common.Interfaces;
using Carrixx.Domain.Inquiries;
using ErrorOr;
using MediatR;

namespace Carrixx.Application.Inquiries.Queries.GetAll;

public sealed class GetAllInquiriesQueryHandler : BaseHandler, IRequestHandler<GetAllInquiriesQuery, ErrorOr<List<Inquiry>>>
{
    private readonly IInquiryRepository _inquiryRepository;

    public GetAllInquiriesQueryHandler(
        ICurrentUserService currentUserService,
        IInquiryRepository inquiryRepository)
        : base(currentUserService)
    {
        _inquiryRepository = inquiryRepository;
    }

    public async Task<ErrorOr<List<Inquiry>>> Handle(GetAllInquiriesQuery request, CancellationToken cancellationToken)
    {
        if (!IsAdmin() && !IsSalesManager() && !IsSalesPerson())
            return Error.Forbidden("Auth.Forbidden", "Not authorized to view inquiries");

        return await _inquiryRepository.GetAllAsync(request.PageNumber, request.PageSize, cancellationToken);
    }
}