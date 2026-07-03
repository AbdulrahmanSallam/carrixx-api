using Carrixx.Domain.Common.ValueObjects;
using Carrixx.Domain.Enums;
using Carrixx.Domain.Vehicles;
using FluentAssertions;

namespace Carrixx.Domain.Tests.Vehicles;

public class VehicleTests
{
    private readonly Price _price;

    public VehicleTests()
    {
        _price = Price.Create(25000, "USD").Value;
    }

    [Fact]
    public void Create_WithValidData_ShouldReturnVehicle()
    {
        // Arrange & Act
        var result = Vehicle.Create(
            "WBA3A5C59DF123456",
            Guid.NewGuid(),
            Guid.NewGuid(),
            2024,
            _price,
            0,
            "Red",
            FuelType.Gasoline,
            TransmissionType.Automatic,
            2000,
            200,
            4,
            5,
            "Test vehicle");

        // Assert
        result.IsError.Should().BeFalse();
        result.Value.VIN.Should().Be("WBA3A5C59DF123456");
        result.Value.Status.Should().Be(VehicleStatus.Available);
        result.Value.DomainEvents.Should().HaveCount(1);
    }

    [Fact]
    public void Create_WithInvalidVinLength_ShouldReturnError()
    {
        // Arrange & Act
        var result = Vehicle.Create(
            "INVALID",
            Guid.NewGuid(),
            Guid.NewGuid(),
            2024,
            _price,
            0,
            "Red",
            FuelType.Gasoline,
            TransmissionType.Automatic,
            2000,
            200,
            4,
            5);

        // Assert
        result.IsError.Should().BeTrue();
        result.Errors.Should().Contain(e => e.Code == "Vehicle.VIN");
    }

    [Fact]
    public void Create_WithNegativeMileage_ShouldReturnError()
    {
        // Arrange & Act
        var result = Vehicle.Create(
            "WBA3A5C59DF123456",
            Guid.NewGuid(),
            Guid.NewGuid(),
            2024,
            _price,
            -1,
            "Red",
            FuelType.Gasoline,
            TransmissionType.Automatic,
            2000,
            200,
            4,
            5);

        // Assert
        result.IsError.Should().BeTrue();
        result.Errors.Should().Contain(e => e.Code == "Vehicle.Mileage");
    }

    [Fact]
    public void MarkAsSold_WhenAvailable_ShouldMarkAsSold()
    {
        // Arrange
        var vehicle = Vehicle.Create(
            "WBA3A5C59DF123456",
            Guid.NewGuid(),
            Guid.NewGuid(),
            2024,
            _price,
            0,
            "Red",
            FuelType.Gasoline,
            TransmissionType.Automatic,
            2000,
            200,
            4,
            5).Value;

        // Act
        var result = vehicle.MarkAsSold(Guid.NewGuid(), 25000, Guid.NewGuid());

        // Assert
        result.IsError.Should().BeFalse();
        vehicle.Status.Should().Be(VehicleStatus.Sold);
        vehicle.DomainEvents.Should().HaveCount(2); // Created + Sold
    }

    [Fact]
    public void MarkAsSold_WhenAlreadySold_ShouldReturnError()
    {
        // Arrange
        var vehicle = Vehicle.Create(
            "WBA3A5C59DF123456",
            Guid.NewGuid(),
            Guid.NewGuid(),
            2024,
            _price,
            0,
            "Red",
            FuelType.Gasoline,
            TransmissionType.Automatic,
            2000,
            200,
            4,
            5).Value;
        vehicle.MarkAsSold(Guid.NewGuid(), 25000, Guid.NewGuid());

        // Act
        var result = vehicle.MarkAsSold(Guid.NewGuid(), 25000, Guid.NewGuid());

        // Assert
        result.IsError.Should().BeTrue();
    }
}