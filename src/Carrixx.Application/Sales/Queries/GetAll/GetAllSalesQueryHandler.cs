using Carrixx.Application.Common;
using Carrixx.Application.Common.Interfaces;
using Carrixx.Domain.Sales;
using ErrorOr;
using MediatR;

namespace Carrixx.Application.Sales.Queries.GetAll;

public sealed class GetAllSalesQueryHandler : BaseHandler, IRequestHandler<GetAllSalesQuery, ErrorOr<List<Sale>>>
{
    private readonly ISaleRepository _saleRepository;

    public GetAllSalesQueryHandler(
        ICurrentUserService currentUserService,
        ISaleRepository saleRepository)
        : base(currentUserService)
    {
        _saleRepository = saleRepository;
    }

    public async Task<ErrorOr<List<Sale>>> Handle(GetAllSalesQuery request, CancellationToken cancellationToken)
    {
        if (!IsAdmin() && !IsSalesManager())
            return Error.Forbidden("Auth.Forbidden", "Not authorized to view all sales");

        return await _saleRepository.GetAllAsync(request.PageNumber, request.PageSize, cancellationToken);
    }
}