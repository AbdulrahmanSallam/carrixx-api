using Ardalis.SmartEnum;

namespace Carrixx.Domain.Enums;

public sealed class VehicleStatus : SmartEnum<VehicleStatus>
{
    public static readonly VehicleStatus Available = new("Available", 1, "Vehicle is available for sale");
    public static readonly VehicleStatus Reserved = new("Reserved", 2, "Vehicle is reserved by a customer");
    public static readonly VehicleStatus Sold = new("Sold", 3, "Vehicle has been sold");
    public static readonly VehicleStatus InService = new("In Service", 4, "Vehicle is being serviced");
    public static readonly VehicleStatus PendingInspection = new("Pending Inspection", 5, "Awaiting inspection");
    public static readonly VehicleStatus OnHold = new("On Hold", 6, "Temporarily on hold");

    public string Description { get; }

    private VehicleStatus(string name, int value, string description) : base(name, value)
    {
        Description = description;
    }

    public bool CanBeSold() => this == Available || this == Reserved;
    public bool IsAvailable() => this == Available;
}