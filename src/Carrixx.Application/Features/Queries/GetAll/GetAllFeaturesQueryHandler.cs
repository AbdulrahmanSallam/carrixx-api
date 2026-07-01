using Carrixx.Application.Common;
using Carrixx.Application.Common.Interfaces;
using Carrixx.Domain.Features;
using ErrorOr;
using MediatR;

namespace Carrixx.Application.Features.Queries.GetAll;

public sealed class GetAllFeaturesQueryHandler : BaseHandler, IRequestHandler<GetAllFeaturesQuery, ErrorOr<List<Feature>>>
{
    private readonly IFeatureRepository _featureRepository;

    public GetAllFeaturesQueryHandler(
        ICurrentUserService currentUserService,
        IFeatureRepository featureRepository)
        : base(currentUserService)
    {
        _featureRepository = featureRepository;
    }

    public async Task<ErrorOr<List<Feature>>> Handle(GetAllFeaturesQuery request, CancellationToken cancellationToken)
    {
        return await _featureRepository.GetAllAsync(cancellationToken);
    }
}