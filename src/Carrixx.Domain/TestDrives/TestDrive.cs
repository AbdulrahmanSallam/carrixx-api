using Carrixx.Domain.Common;
using Carrixx.Domain.Users;
using Carrixx.Domain.Vehicles;
using ErrorOr;
using Throw;

namespace Carrixx.Domain.TestDrives;

public sealed class TestDrive : Entity
{
    public Guid VehicleId { get; private set; }
    public Guid CustomerId { get; private set; }
    public DateTime ScheduledDate { get; private set; }
    public TimeSpan Duration { get; private set; }
    public string Status { get; private set; } // Scheduled, Completed, Cancelled, NoShow
    public string? Notes { get; private set; }

    public Vehicle Vehicle { get; private set; } = null!;
    public User Customer { get; private set; } = null!;

    private TestDrive() { }

    private TestDrive(
        Guid vehicleId,
        Guid customerId,
        DateTime scheduledDate,
        TimeSpan duration,
        string? notes)
    {
        VehicleId = vehicleId;
        CustomerId = customerId;
        ScheduledDate = scheduledDate;
        Duration = duration;
        Status = "Scheduled";
        Notes = notes;
    }

    public static ErrorOr<TestDrive> Create(
        Guid vehicleId,
        Guid customerId,
        DateTime scheduledDate,
        TimeSpan duration,
        string? notes = null)
    {
        var errors = new List<Error>();

        if (vehicleId == Guid.Empty)
            errors.Add(Error.Validation("TestDrive.VehicleId", "Vehicle is required"));
        if (customerId == Guid.Empty)
            errors.Add(Error.Validation("TestDrive.CustomerId", "Customer is required"));
        if (scheduledDate <= DateTime.UtcNow)
            errors.Add(Error.Validation("TestDrive.ScheduledDate", "Scheduled date must be in the future"));
        if (duration.TotalMinutes < 15 || duration.TotalHours > 4)
            errors.Add(Error.Validation("TestDrive.Duration", "Duration must be between 15 minutes and 4 hours"));

        if (errors.Any())
            return errors;

        return new TestDrive(vehicleId, customerId, scheduledDate, duration, notes?.Trim());
    }

    public static TestDrive CreateOrThrow(
        Guid vehicleId,
        Guid customerId,
        DateTime scheduledDate,
        TimeSpan duration,
        string? notes = null)
    {
        vehicleId.Throw().IfDefault();
        customerId.Throw().IfDefault();
        scheduledDate.Throw().IfLessThanOrEqualTo(DateTime.UtcNow);
        duration.TotalMinutes.Throw().IfLessThan(15);
        duration.TotalHours.Throw().IfGreaterThan(4);

        return new TestDrive(vehicleId, customerId, scheduledDate, duration, notes?.Trim());
    }

    public void Complete(string? notes = null)
    {
        Status = "Completed";
        Notes = notes?.Trim() ?? Notes;
        UpdateTimestamp();
    }

    public void Cancel(string? notes = null)
    {
        Status = "Cancelled";
        Notes = notes?.Trim() ?? Notes;
        UpdateTimestamp();
    }

    public void MarkAsNoShow()
    {
        Status = "NoShow";
        UpdateTimestamp();
    }

    public void Reschedule(DateTime newDate, TimeSpan newDuration)
    {
        if (newDate <= DateTime.UtcNow)
            throw new ArgumentException("New scheduled date must be in the future");
        if (newDuration.TotalMinutes < 15 || newDuration.TotalHours > 4)
            throw new ArgumentException("Duration must be between 15 minutes and 4 hours");

        ScheduledDate = newDate;
        Duration = newDuration;
        UpdateTimestamp();
    }
}