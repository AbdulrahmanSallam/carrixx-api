using Carrixx.Application.Common;
using Carrixx.Application.Common.Interfaces;
using Carrixx.Domain.Sales;
using ErrorOr;
using MediatR;

namespace Carrixx.Application.Sales.Queries.GetReport;

public sealed class GetSalesReportQueryHandler : BaseHandler, IRequestHandler<GetSalesReportQuery, ErrorOr<List<Sale>>>
{
    private readonly ISaleRepository _saleRepository;

    public GetSalesReportQueryHandler(
        ICurrentUserService currentUserService,
        ISaleRepository saleRepository)
        : base(currentUserService)
    {
        _saleRepository = saleRepository;
    }

    public async Task<ErrorOr<List<Sale>>> Handle(GetSalesReportQuery request, CancellationToken cancellationToken)
    {
        if (!IsAdmin() && !IsSalesManager())
            return Error.Forbidden("Auth.Forbidden", "Not authorized to view sales report");

        return await _saleRepository.GetAllAsync(1, int.MaxValue, cancellationToken);
    }
}