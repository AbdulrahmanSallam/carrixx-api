using Carrixx.Domain.Brands;
using Carrixx.Domain.Common;
using Carrixx.Domain.Common.ValueObjects;
using Carrixx.Domain.Enums;
using Carrixx.Domain.Features;
using Carrixx.Domain.Inquiries;
using Carrixx.Domain.Models;
using Carrixx.Domain.Sales;
using Carrixx.Domain.TestDrives;
using Carrixx.Domain.Vehicles.Events;
using ErrorOr;
using Throw;

namespace Carrixx.Domain.Vehicles;

public sealed class Vehicle : Entity
{
    public string VIN { get; private set; }
    public Guid BrandId { get; private set; }
    public Guid ModelId { get; private set; }
    public int Year { get; private set; }
    public Price Price { get; private set; }
    public int Mileage { get; private set; }
    public string Color { get; private set; }
    public FuelType FuelType { get; private set; }
    public TransmissionType Transmission { get; private set; }
    public int EngineSize { get; private set; }
    public int Horsepower { get; private set; }
    public int Doors { get; private set; }
    public int Seats { get; private set; }
    public string? Description { get; private set; }
    public VehicleStatus Status { get; private set; }
    public bool IsFeatured { get; private set; }
    public DateTime ListedDate { get; private set; }

    public Brand Brand { get; private set; } = null!;
    public Model Model { get; private set; } = null!;

    private readonly List<VehicleImage> _images = new();
    public IReadOnlyCollection<VehicleImage> Images => _images.AsReadOnly();

    private readonly List<VehicleFeature> _vehicleFeatures = new();
    public IReadOnlyCollection<VehicleFeature> VehicleFeatures => _vehicleFeatures.AsReadOnly();

    private readonly List<Sale> _sales = new();
    public IReadOnlyCollection<Sale> Sales => _sales.AsReadOnly();

    private readonly List<Inquiry> _inquiries = new();
    public IReadOnlyCollection<Inquiry> Inquiries => _inquiries.AsReadOnly();

    private readonly List<TestDrive> _testDrives = new();
    public IReadOnlyCollection<TestDrive> TestDrives => _testDrives.AsReadOnly();

    private Vehicle() { }

    private Vehicle(
        string vin,
        Guid brandId,
        Guid modelId,
        int year,
        Price price,
        int mileage,
        string color,
        FuelType fuelType,
        TransmissionType transmission,
        int engineSize,
        int horsepower,
        int doors,
        int seats,
        string? description)
    {
        VIN = vin;
        BrandId = brandId;
        ModelId = modelId;
        Year = year;
        Price = price;
        Mileage = mileage;
        Color = color;
        FuelType = fuelType;
        Transmission = transmission;
        EngineSize = engineSize;
        Horsepower = horsepower;
        Doors = doors;
        Seats = seats;
        Description = description;
        Status = VehicleStatus.Available;
        IsFeatured = false;
        ListedDate = DateTime.UtcNow;
    }

    public static ErrorOr<Vehicle> Create(
        string vin,
        Guid brandId,
        Guid modelId,
        int year,
        Price price,
        int mileage,
        string color,
        FuelType fuelType,
        TransmissionType transmission,
        int engineSize,
        int horsepower,
        int doors,
        int seats,
        string? description = null)
    {
        var errors = new List<Error>();

        if (string.IsNullOrWhiteSpace(vin))
            errors.Add(Error.Validation("Vehicle.VIN", "VIN is required"));
        if (vin?.Length != 17)
            errors.Add(Error.Validation("Vehicle.VIN", "VIN must be exactly 17 characters"));
        if (brandId == Guid.Empty)
            errors.Add(Error.Validation("Vehicle.BrandId", "Brand is required"));
        if (modelId == Guid.Empty)
            errors.Add(Error.Validation("Vehicle.ModelId", "Model is required"));
        if (year < 1886 || year > DateTime.UtcNow.Year + 2)
            errors.Add(Error.Validation("Vehicle.Year", $"Year must be between 1886 and {DateTime.UtcNow.Year + 2}"));
        if (mileage < 0)
            errors.Add(Error.Validation("Vehicle.Mileage", "Mileage cannot be negative"));
        if (string.IsNullOrWhiteSpace(color))
            errors.Add(Error.Validation("Vehicle.Color", "Color is required"));
        if (engineSize <= 0)
            errors.Add(Error.Validation("Vehicle.EngineSize", "Engine size must be greater than 0"));
        if (horsepower <= 0)
            errors.Add(Error.Validation("Vehicle.Horsepower", "Horsepower must be greater than 0"));
        if (doors < 2 || doors > 6)
            errors.Add(Error.Validation("Vehicle.Doors", "Doors must be between 2 and 6"));
        if (seats < 2 || seats > 9)
            errors.Add(Error.Validation("Vehicle.Seats", "Seats must be between 2 and 9"));

        if (errors.Any())
            return errors;

        var vehicle = new Vehicle(
            vin.Trim().ToUpperInvariant(),
            brandId,
            modelId,
            year,
            price,
            mileage,
            color.Trim(),
            fuelType,
            transmission,
            engineSize,
            horsepower,
            doors,
            seats,
            description?.Trim());

        vehicle.AddDomainEvent(new VehicleCreatedEvent(
            vehicle.Id, vehicle.VIN, vehicle.Price.Amount, vehicle.BrandId, vehicle.ModelId));

        return vehicle;
    }

    public static Vehicle CreateOrThrow(
        string vin,
        Guid brandId,
        Guid modelId,
        int year,
        Price price,
        int mileage,
        string color,
        FuelType fuelType,
        TransmissionType transmission,
        int engineSize,
        int horsepower,
        int doors,
        int seats,
        string? description = null)
    {
        vin.ThrowIfNull().IfWhiteSpace();
        vin.Throw().IfLengthNotEquals(17);
        brandId.Throw().IfDefault();
        modelId.Throw().IfDefault();
        year.Throw().IfLessThan(1886).IfGreaterThan(DateTime.UtcNow.Year + 2);
        mileage.Throw().IfLessThan(0);
        color.ThrowIfNull().IfWhiteSpace();
        engineSize.Throw().IfLessThan(1);
        horsepower.Throw().IfLessThan(1);
        doors.Throw().IfLessThan(2).IfGreaterThan(6);
        seats.Throw().IfLessThan(2).IfGreaterThan(9);

        var vehicle = new Vehicle(
            vin.Trim().ToUpperInvariant(),
            brandId,
            modelId,
            year,
            price,
            mileage,
            color.Trim(),
            fuelType,
            transmission,
            engineSize,
            horsepower,
            doors,
            seats,
            description?.Trim());

        vehicle.AddDomainEvent(new VehicleCreatedEvent(
            vehicle.Id, vehicle.VIN, vehicle.Price.Amount, vehicle.BrandId, vehicle.ModelId));

        return vehicle;
    }

    public ErrorOr<Success> UpdateDetails(Price price, int mileage, string color, string? description)
    {
        if (mileage < 0)
            return Error.Validation("Vehicle.Mileage", "Mileage cannot be negative");
        if (string.IsNullOrWhiteSpace(color))
            return Error.Validation("Vehicle.Color", "Color is required");

        var oldPrice = Price.Amount;
        Price = price;
        Mileage = mileage;
        Color = color.Trim();
        Description = description?.Trim() ?? Description;
        UpdateTimestamp();

        if (oldPrice != price.Amount)
            AddDomainEvent(new VehiclePriceUpdatedEvent(Id, oldPrice, price.Amount));

        return Result.Success;
    }

    public ErrorOr<Success> UpdateStatus(VehicleStatus newStatus)
    {
        if (Status == VehicleStatus.Sold)
            return Error.Conflict("Vehicle.AlreadySold", "Cannot change status of sold vehicle");

        var oldStatus = Status.Name;
        Status = newStatus;
        UpdateTimestamp();
        AddDomainEvent(new VehicleStatusChangedEvent(Id, oldStatus, newStatus.Name));
        return Result.Success;
    }

    public ErrorOr<Success> MarkAsSold(Guid saleId, decimal salePrice, Guid customerId)
    {
        if (Status == VehicleStatus.Sold)
            return Error.Conflict("Vehicle.AlreadySold", "Vehicle has already been sold");

        Status = VehicleStatus.Sold;
        UpdateTimestamp();
        AddDomainEvent(new VehicleSoldEvent(Id, saleId, salePrice, customerId));
        return Result.Success;
    }

    public void MarkAsFeatured() { IsFeatured = true; UpdateTimestamp(); }
    public void UnmarkAsFeatured() { IsFeatured = false; UpdateTimestamp(); }
    public void AddImage(VehicleImage image) => _images.Add(image);

    public ErrorOr<Success> AddFeature(Feature feature, string? additionalInfo = null)
    {
        feature.ThrowIfNull();

        var vehicleFeatureResult = VehicleFeature.Create(Id, feature.Id, additionalInfo);

        if (vehicleFeatureResult.IsError)
            return vehicleFeatureResult.Errors;

        _vehicleFeatures.Add(vehicleFeatureResult.Value);
        return Result.Success;
    }
}