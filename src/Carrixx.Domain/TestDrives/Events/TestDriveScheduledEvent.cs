using Carrixx.Domain.Common;

namespace Carrixx.Domain.TestDrives.Events;

public sealed class TestDriveScheduledEvent : DomainEvent
{
    public Guid TestDriveId { get; }
    public Guid VehicleId { get; }
    public Guid CustomerId { get; }
    public DateTime ScheduledDate { get; }

    public TestDriveScheduledEvent(Guid testDriveId, Guid vehicleId, Guid customerId, DateTime scheduledDate, Guid? userId = null)
        : base(userId)
    {
        TestDriveId = testDriveId;
        VehicleId = vehicleId;
        CustomerId = customerId;
        ScheduledDate = scheduledDate;
    }
}