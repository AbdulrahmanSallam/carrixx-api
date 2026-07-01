using Carrixx.Application.Common;
using Carrixx.Application.Common.Interfaces;
using Carrixx.Domain.Common.ValueObjects;
using Carrixx.Domain.Inquiries;
using ErrorOr;
using MediatR;

namespace Carrixx.Application.Inquiries.Commands.Create;

public sealed class CreateInquiryCommandHandler : BaseHandler, IRequestHandler<CreateInquiryCommand, ErrorOr<Inquiry>>
{
    private readonly IVehicleRepository _vehicleRepository;
    private readonly IInquiryRepository _inquiryRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateInquiryCommandHandler(
        ICurrentUserService currentUserService,
        IVehicleRepository vehicleRepository,
        IInquiryRepository inquiryRepository,
        IUnitOfWork unitOfWork)
        : base(currentUserService)
    {
        _vehicleRepository = vehicleRepository;
        _inquiryRepository = inquiryRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Inquiry>> Handle(CreateInquiryCommand request, CancellationToken cancellationToken)
    {
        if (request.VehicleId.HasValue)
        {
            var vehicle = await _vehicleRepository.GetByIdAsync(request.VehicleId.Value, cancellationToken);
            if (vehicle is null)
                return Error.NotFound("Vehicle.NotFound", "Vehicle not found");
        }

        var contactInfoResult = ContactInfo.Create(request.Email, request.PhoneNumber);
        if (contactInfoResult.IsError)
            return contactInfoResult.Errors;

        var inquiryResult = Inquiry.Create(
            request.VehicleId, null, request.CustomerName,
            contactInfoResult.Value, request.Message);

        if (inquiryResult.IsError)
            return inquiryResult.Errors;

        _inquiryRepository.Add(inquiryResult.Value);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return inquiryResult.Value;
    }
}