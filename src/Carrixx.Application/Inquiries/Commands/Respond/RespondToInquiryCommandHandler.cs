using Carrixx.Application.Common;
using Carrixx.Application.Common.Interfaces;
using Carrixx.Domain.Inquiries;
using ErrorOr;
using MediatR;

namespace Carrixx.Application.Inquiries.Commands.Respond;

public sealed class RespondToInquiryCommandHandler : BaseHandler, IRequestHandler<RespondToInquiryCommand, ErrorOr<Inquiry>>
{
    private readonly IInquiryRepository _inquiryRepository;
    private readonly IUnitOfWork _unitOfWork;

    public RespondToInquiryCommandHandler(
        ICurrentUserService currentUserService,
        IInquiryRepository inquiryRepository,
        IUnitOfWork unitOfWork)
        : base(currentUserService)
    {
        _inquiryRepository = inquiryRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Inquiry>> Handle(RespondToInquiryCommand request, CancellationToken cancellationToken)
    {
        if (!IsAdmin() && !IsSalesManager() && !IsSalesPerson())
            return Error.Forbidden("Auth.Forbidden", "Not authorized to respond to inquiries");

        var inquiry = await _inquiryRepository.GetByIdAsync(request.InquiryId, cancellationToken);
        if (inquiry is null)
            return Error.NotFound("Inquiry.NotFound", "Inquiry not found");

        var responseResult = inquiry.AddResponse(request.Response);
        if (responseResult.IsError)
            return responseResult.Errors;

        _inquiryRepository.Update(inquiry);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return inquiry;
    }
}