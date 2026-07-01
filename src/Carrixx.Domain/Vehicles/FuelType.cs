using Ardalis.SmartEnum;

namespace Carrixx.Domain.Vehicles;

public sealed class FuelType : SmartEnum<FuelType>
{
    public static readonly FuelType Gasoline = new("Gasoline", 1, "Gasoline/Petrol");
    public static readonly FuelType Diesel = new("Diesel", 2, "Diesel");
    public static readonly FuelType Electric = new("Electric", 3, "Electric");
    public static readonly FuelType Hybrid = new("Hybrid", 4, "Hybrid");
    public static readonly FuelType PlugInHybrid = new("Plug-in Hybrid", 5, "Plug-in Hybrid");
    public static readonly FuelType CNG = new("CNG", 6, "Compressed Natural Gas");
    public static readonly FuelType LPG = new("LPG", 7, "Liquefied Petroleum Gas");
    public static readonly FuelType Hydrogen = new("Hydrogen", 8, "Hydrogen Fuel Cell");

    public string Description { get; }

    private FuelType(string name, int value, string description) : base(name, value)
    {
        Description = description;
    }

    public bool IsEcoFriendly() => this == Electric || this == Hybrid || this == PlugInHybrid || this == Hydrogen;
}