using Carrixx.Application.Common;
using Carrixx.Application.Common.Authorization;
using Carrixx.Application.Common.Interfaces;
using Carrixx.Domain.Features;
using ErrorOr;
using MediatR;

namespace Carrixx.Application.Features.Commands.Update;

public sealed class UpdateFeatureCommandHandler : BaseHandler, IRequestHandler<UpdateFeatureCommand, ErrorOr<Feature>>
{
    private readonly IFeatureRepository _featureRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateFeatureCommandHandler(
        ICurrentUserService currentUserService,
        IFeatureRepository featureRepository,
        IUnitOfWork unitOfWork)
        : base(currentUserService)
    {
        _featureRepository = featureRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Feature>> Handle(UpdateFeatureCommand request, CancellationToken cancellationToken)
    {
        if (!IsAdmin() && !IsInventoryManager())
            return Error.Forbidden("Auth.Forbidden", "Only admins and inventory managers can update features");

        var feature = await _featureRepository.GetByIdAsync(request.FeatureId, cancellationToken);
        if (feature is null)
            return Error.NotFound("Feature.NotFound", "Feature not found");

        var updateResult = feature.Update(request.Name, request.Description, request.Category);
        if (updateResult.IsError)
            return updateResult.Errors;

        _featureRepository.Update(feature);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return feature;
    }
}