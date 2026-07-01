using Carrixx.Application.Common;
using Carrixx.Application.Common.Authorization;
using Carrixx.Application.Common.Interfaces;
using Carrixx.Domain.Features;
using ErrorOr;
using MediatR;

namespace Carrixx.Application.Features.Commands.Create;

public sealed class CreateFeatureCommandHandler : BaseHandler, IRequestHandler<CreateFeatureCommand, ErrorOr<Feature>>
{
    private readonly IFeatureRepository _featureRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateFeatureCommandHandler(
        ICurrentUserService currentUserService,
        IFeatureRepository featureRepository,
        IUnitOfWork unitOfWork)
        : base(currentUserService)
    {
        _featureRepository = featureRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Feature>> Handle(CreateFeatureCommand request, CancellationToken cancellationToken)
    {
        if (!IsAdmin() && !IsInventoryManager())
            return Error.Forbidden("Auth.Forbidden", "Only admins and inventory managers can create features");

        var existingFeature = await _featureRepository.ExistsByNameAsync(request.Name, cancellationToken);
        if (existingFeature)
            return Error.Conflict("Feature.Exists", "Feature with this name already exists");

        var featureResult = Feature.Create(request.Name, request.Description, request.Category);
        if (featureResult.IsError)
            return featureResult.Errors;

        _featureRepository.Add(featureResult.Value);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return featureResult.Value;
    }
}