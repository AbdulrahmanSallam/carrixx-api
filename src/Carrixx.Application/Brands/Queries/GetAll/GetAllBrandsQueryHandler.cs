using Carrixx.Application.Common;
using Carrixx.Application.Common.Interfaces;
using Carrixx.Domain.Brands;
using ErrorOr;
using MediatR;

namespace Carrixx.Application.Brands.Queries.GetAll;

public sealed class GetAllBrandsQueryHandler : BaseHandler, IRequestHandler<GetAllBrandsQuery, ErrorOr<List<Brand>>>
{
    private readonly IBrandRepository _brandRepository;

    public GetAllBrandsQueryHandler(
        ICurrentUserService currentUserService,
        IBrandRepository brandRepository)
        : base(currentUserService)
    {
        _brandRepository = brandRepository;
    }

    public async Task<ErrorOr<List<Brand>>> Handle(GetAllBrandsQuery request, CancellationToken cancellationToken)
    {
        return await _brandRepository.GetAllAsync(cancellationToken);
    }
}