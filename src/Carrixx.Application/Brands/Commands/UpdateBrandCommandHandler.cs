using Carrixx.Application.Common;
using Carrixx.Application.Common.Interfaces;
using Carrixx.Domain.Brands;
using ErrorOr;
using MediatR;

namespace Carrixx.Application.Brands.Commands.Update;

public sealed class UpdateBrandCommandHandler : BaseHandler, IRequestHandler<UpdateBrandCommand, ErrorOr<Brand>>
{
    private readonly IBrandRepository _brandRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateBrandCommandHandler(
        ICurrentUserService currentUserService,
        IBrandRepository brandRepository,
        IUnitOfWork unitOfWork)
        : base(currentUserService)
    {
        _brandRepository = brandRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Brand>> Handle(UpdateBrandCommand request, CancellationToken cancellationToken)
    {
        if (!IsAdmin() && !IsInventoryManager())
            return Error.Forbidden("Auth.Forbidden", "Only admins and inventory managers can update brands");

        var brand = await _brandRepository.GetByIdAsync(request.BrandId, cancellationToken);
        if (brand is null)
            return Error.NotFound("Brand.NotFound", "Brand not found");

        var updateResult = brand.Update(request.Name, request.LogoUrl, request.CountryOfOrigin, request.Description);
        if (updateResult.IsError)
            return updateResult.Errors;

        _brandRepository.Update(brand);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return brand;
    }
}