using Carrixx.Domain.Sales;
using ErrorOr;
using MediatR;

namespace Carrixx.Application.Sales.Commands.Create;

public sealed record CreateSaleCommand(
    Guid VehicleId,
    Guid CustomerId,
    decimal SalePrice,
    string Currency,
    string PaymentMethod,
    string? Notes) : IRequest<ErrorOr<Sale>>;