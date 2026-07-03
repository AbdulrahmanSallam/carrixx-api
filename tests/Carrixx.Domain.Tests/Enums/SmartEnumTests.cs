using Carrixx.Domain.Enums;
using Carrixx.Domain.Users;
using Carrixx.Domain.Vehicles;
using FluentAssertions;

namespace Carrixx.Domain.Tests.Enums;

public class SmartEnumTests
{
    [Fact]
    public void VehicleStatus_CanBeSold_WhenAvailable_ShouldReturnTrue()
    {
        VehicleStatus.Available.CanBeSold().Should().BeTrue();
    }

    [Fact]
    public void VehicleStatus_CanBeSold_WhenSold_ShouldReturnFalse()
    {
        VehicleStatus.Sold.CanBeSold().Should().BeFalse();
    }

    [Fact]
    public void FuelType_IsEcoFriendly_WhenElectric_ShouldReturnTrue()
    {
        FuelType.Electric.IsEcoFriendly().Should().BeTrue();
    }

    [Fact]
    public void FuelType_IsEcoFriendly_WhenDiesel_ShouldReturnFalse()
    {
        FuelType.Diesel.IsEcoFriendly().Should().BeFalse();
    }

    [Fact]
    public void UserRole_CanManageInventory_WhenAdmin_ShouldReturnTrue()
    {
        UserRole.Admin.CanManageInventory().Should().BeTrue();
    }

    [Fact]
    public void UserRole_CanManageInventory_WhenCustomer_ShouldReturnFalse()
    {
        UserRole.Customer.CanManageInventory().Should().BeFalse();
    }

    [Fact]
    public void TryFromName_WithValidName_ShouldReturnSmartEnum()
    {
        var result = VehicleStatus.TryFromName("Available", out var status);

        result.Should().BeTrue();
        status.Should().Be(VehicleStatus.Available);
    }

    [Fact]
    public void TryFromName_WithInvalidName_ShouldReturnFalse()
    {
        var result = VehicleStatus.TryFromName("NonExistent", out _);

        result.Should().BeFalse();
    }
}