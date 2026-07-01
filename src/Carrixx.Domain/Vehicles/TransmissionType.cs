using Ardalis.SmartEnum;

namespace Carrixx.Domain.Vehicles;

public sealed class TransmissionType : SmartEnum<TransmissionType>
{
    public static readonly TransmissionType Manual = new("Manual", 1, "Manual Transmission");
    public static readonly TransmissionType Automatic = new("Automatic", 2, "Automatic Transmission");
    public static readonly TransmissionType SemiAutomatic = new("Semi-Automatic", 3, "Semi-Automatic");
    public static readonly TransmissionType CVT = new("CVT", 4, "Continuously Variable Transmission");
    public static readonly TransmissionType DCT = new("DCT", 5, "Dual-Clutch Transmission");
    public static readonly TransmissionType AMT = new("AMT", 6, "Automated Manual Transmission");

    public string Description { get; }

    private TransmissionType(string name, int value, string description) : base(name, value)
    {
        Description = description;
    }
}