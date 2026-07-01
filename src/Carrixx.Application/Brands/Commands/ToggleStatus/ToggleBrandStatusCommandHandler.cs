using Carrixx.Application.Common;
using Carrixx.Application.Common.Interfaces;
using Carrixx.Domain.Brands;
using ErrorOr;
using MediatR;

namespace Carrixx.Application.Brands.Commands.ToggleStatus;

public sealed class ToggleBrandStatusCommandHandler : BaseHandler, IRequestHandler<ToggleBrandStatusCommand, ErrorOr<Brand>>
{
    private readonly IBrandRepository _brandRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ToggleBrandStatusCommandHandler(
        ICurrentUserService currentUserService,
        IBrandRepository brandRepository,
        IUnitOfWork unitOfWork)
        : base(currentUserService)
    {
        _brandRepository = brandRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Brand>> Handle(ToggleBrandStatusCommand request, CancellationToken cancellationToken)
    {
        if (!IsAdmin())
            return Error.Forbidden("Auth.Forbidden", "Only admins can toggle brand status");

        var brand = await _brandRepository.GetByIdAsync(request.BrandId, cancellationToken);
        if (brand is null)
            return Error.NotFound("Brand.NotFound", "Brand not found");

        ErrorOr<Success> result;
        if (brand.IsActive)
            result = brand.Deactivate();
        else
            result = brand.Activate();

        if (result.IsError)
            return result.Errors;

        _brandRepository.Update(brand);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return brand;
    }
}