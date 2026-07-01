using Carrixx.Domain.Vehicles.Events;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Carrixx.Application.Vehicles.Events;

public sealed class VehicleCreatedEventHandler : INotificationHandler<VehicleCreatedEvent>
{
    private readonly ILogger<VehicleCreatedEventHandler> _logger;

    public VehicleCreatedEventHandler(ILogger<VehicleCreatedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(VehicleCreatedEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Vehicle created: {VehicleId} - {VIN} - Price: {Price}",
            notification.VehicleId, notification.VIN, notification.Price);
        return Task.CompletedTask;
    }
}
