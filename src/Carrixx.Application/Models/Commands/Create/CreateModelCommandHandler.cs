using Carrixx.Application.Common;
using Carrixx.Application.Common.Authorization;
using Carrixx.Application.Common.Interfaces;
using Carrixx.Domain.Models;
using ErrorOr;
using MediatR;

namespace Carrixx.Application.Models.Commands.Create;

public sealed class CreateModelCommandHandler : BaseHandler, IRequestHandler<CreateModelCommand, ErrorOr<Model>>
{
    private readonly IModelRepository _modelRepository;
    private readonly IBrandRepository _brandRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateModelCommandHandler(
        ICurrentUserService currentUserService,
        IModelRepository modelRepository,
        IBrandRepository brandRepository,
        IUnitOfWork unitOfWork)
        : base(currentUserService)
    {
        _modelRepository = modelRepository;
        _brandRepository = brandRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Model>> Handle(CreateModelCommand request, CancellationToken cancellationToken)
    {
        if (!IsAdmin() && !IsInventoryManager())
            return Error.Forbidden("Auth.Forbidden", "Only admins and inventory managers can create models");

        var brand = await _brandRepository.GetByIdAsync(request.BrandId, cancellationToken);
        if (brand is null)
            return Error.NotFound("Brand.NotFound", "Brand not found");

        var modelResult = Model.Create(request.Name, request.Year, request.BrandId, request.BodyType);
        if (modelResult.IsError)
            return modelResult.Errors;

        _modelRepository.Add(modelResult.Value);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return modelResult.Value;
    }
}