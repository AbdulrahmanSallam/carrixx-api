using Carrixx.Domain.Sales;
using ErrorOr;
using MediatR;

namespace Carrixx.Application.Sales.Queries.GetReport;

public sealed record GetSalesReportQuery : IRequest<ErrorOr<List<Sale>>>;