using Carrixx.Domain.Common;

namespace Carrixx.Domain.Vehicles.Events;

public sealed class VehicleStatusChangedEvent : DomainEvent
{
    public Guid VehicleId { get; }
    public string OldStatus { get; }
    public string NewStatus { get; }

    public VehicleStatusChangedEvent(Guid vehicleId, string oldStatus, string newStatus, Guid? userId = null)
        : base(userId)
    {
        VehicleId = vehicleId;
        OldStatus = oldStatus;
        NewStatus = newStatus;
    }
}