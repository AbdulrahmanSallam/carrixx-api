using Carrixx.Application.Common;
using Carrixx.Application.Common.Interfaces;
using Carrixx.Domain.Brands;
using ErrorOr;
using MediatR;

namespace Carrixx.Application.Brands.Queries.GetById;

public sealed class GetBrandByIdQueryHandler : BaseHandler, IRequestHandler<GetBrandByIdQuery, ErrorOr<Brand>>
{
    private readonly IBrandRepository _brandRepository;

    public GetBrandByIdQueryHandler(
        ICurrentUserService currentUserService,
        IBrandRepository brandRepository)
        : base(currentUserService)
    {
        _brandRepository = brandRepository;
    }

    public async Task<ErrorOr<Brand>> Handle(GetBrandByIdQuery request, CancellationToken cancellationToken)
    {
        var brand = await _brandRepository.GetByIdWithDetailsAsync(request.BrandId, cancellationToken);
        if (brand is null)
            return Error.NotFound("Brand.NotFound", "Brand not found");

        return brand;
    }
}