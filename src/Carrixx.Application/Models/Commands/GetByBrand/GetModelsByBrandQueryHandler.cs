using Carrixx.Application.Common;
using Carrixx.Application.Common.Interfaces;
using Carrixx.Domain.Models;
using ErrorOr;
using MediatR;

namespace Carrixx.Application.Models.Queries.GetByBrand;

public sealed class GetModelsByBrandQueryHandler : BaseHandler, IRequestHandler<GetModelsByBrandQuery, ErrorOr<List<Model>>>
{
    private readonly IModelRepository _modelRepository;

    public GetModelsByBrandQueryHandler(
        ICurrentUserService currentUserService,
        IModelRepository modelRepository)
        : base(currentUserService)
    {
        _modelRepository = modelRepository;
    }

    public async Task<ErrorOr<List<Model>>> Handle(GetModelsByBrandQuery request, CancellationToken cancellationToken)
    {
        return await _modelRepository.GetByBrandIdAsync(request.BrandId, cancellationToken);
    }
}