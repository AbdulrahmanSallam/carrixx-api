using Carrixx.Domain.Sales.Events;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Carrixx.Application.Sales.Events;

public sealed class SaleCompletedEventHandler : INotificationHandler<SaleCompletedEvent>
{
    private readonly ILogger<SaleCompletedEventHandler> _logger;

    public SaleCompletedEventHandler(ILogger<SaleCompletedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(SaleCompletedEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Sale completed: {SaleId} - Vehicle: {VehicleId} - Price: {SalePrice} - SalesPerson: {SalesPersonId}",
            notification.SaleId, notification.VehicleId, notification.SalePrice, notification.SalesPersonId);
        return Task.CompletedTask;
    }
}