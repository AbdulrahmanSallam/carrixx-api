using Carrixx.Domain.Vehicles.Events;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Carrixx.Application.Vehicles.Events;

public sealed class VehicleSoldEventHandler : INotificationHandler<VehicleSoldEvent>
{
    private readonly ILogger<VehicleSoldEventHandler> _logger;

    public VehicleSoldEventHandler(ILogger<VehicleSoldEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(VehicleSoldEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Vehicle sold: {VehicleId} - Sale: {SaleId} - Price: {SalePrice}",
            notification.VehicleId, notification.SaleId, notification.SalePrice);
        return Task.CompletedTask;
    }
}