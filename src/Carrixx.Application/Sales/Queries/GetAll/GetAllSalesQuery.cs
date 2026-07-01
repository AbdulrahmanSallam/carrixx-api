using Carrixx.Domain.Sales;
using ErrorOr;
using MediatR;

namespace Carrixx.Application.Sales.Queries.GetAll;

public sealed record GetAllSalesQuery(int PageNumber = 1, int PageSize = 10) : IRequest<ErrorOr<List<Sale>>>;