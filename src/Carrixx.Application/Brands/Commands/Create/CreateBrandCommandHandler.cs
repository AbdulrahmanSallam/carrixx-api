using Carrixx.Application.Common;
using Carrixx.Application.Common.Authorization;
using Carrixx.Application.Common.Interfaces;
using Carrixx.Domain.Brands;
using ErrorOr;
using MediatR;

namespace Carrixx.Application.Brands.Commands.Create;

public sealed class CreateBrandCommandHandler : BaseHandler, IRequestHandler<CreateBrandCommand, ErrorOr<Brand>>
{
    private readonly IBrandRepository _brandRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateBrandCommandHandler(
        ICurrentUserService currentUserService,
        IBrandRepository brandRepository,
        IUnitOfWork unitOfWork)
        : base(currentUserService)
    {
        _brandRepository = brandRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Brand>> Handle(CreateBrandCommand request, CancellationToken cancellationToken)
    {
        if (!IsAdmin() && !IsInventoryManager())
            return Error.Forbidden("Auth.Forbidden", "Only admins and inventory managers can create brands");

        var existingBrand = await _brandRepository.ExistsByNameAsync(request.Name, cancellationToken);
        if (existingBrand)
            return Error.Conflict("Brand.Exists", "Brand with this name already exists");

        var brandResult = Brand.Create(request.Name, request.LogoUrl, request.CountryOfOrigin, request.Description);
        if (brandResult.IsError)
            return brandResult.Errors;

        _brandRepository.Add(brandResult.Value);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return brandResult.Value;
    }
}