using Carrixx.Application.Common.Interfaces;
using Carrixx.Application.Tests.TestHelpers;
using Carrixx.Application.Vehicles.Queries.GetById;
using Carrixx.Domain.Brands;
using Carrixx.Domain.Common.ValueObjects;
using Carrixx.Domain.Enums;
using Carrixx.Domain.Models;
using Carrixx.Domain.Vehicles;
using FluentAssertions;
using Moq;

namespace Carrixx.Application.Tests.Vehicles;

public class GetVehicleByIdQueryHandlerTests
{
    private readonly Mock<IVehicleRepository> _vehicleRepositoryMock;
    private readonly GetVehicleByIdQueryHandler _handler;

    public GetVehicleByIdQueryHandlerTests()
    {
        _vehicleRepositoryMock = new Mock<IVehicleRepository>();
        _handler = new GetVehicleByIdQueryHandler(
            TestUtils.CreateCurrentUserService().Object,
            _vehicleRepositoryMock.Object);
    }

    [Fact]
    public async Task Handle_WithExistingVehicle_ShouldReturnVehicle()
    {
        // Arrange
        var vehicleId = Guid.NewGuid();
        var vehicle = CreateTestVehicle();
        var query = new GetVehicleByIdQuery(vehicleId);

        _vehicleRepositoryMock.Setup(x => x.GetByIdWithDetailsAsync(vehicleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(vehicle);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsError.Should().BeFalse();
        result.Value.Should().NotBeNull();
        result.Value.VIN.Should().Be(vehicle.VIN);
        result.Value.Year.Should().Be(vehicle.Year);
        result.Value.Color.Should().Be(vehicle.Color);
    }

    [Fact]
    public async Task Handle_WithNonExistentVehicle_ShouldReturnNotFound()
    {
        // Arrange
        var vehicleId = Guid.NewGuid();
        var query = new GetVehicleByIdQuery(vehicleId);

        _vehicleRepositoryMock.Setup(x => x.GetByIdWithDetailsAsync(vehicleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Vehicle?)null);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsError.Should().BeTrue();
        result.Errors.Should().Contain(e => e.Code == "Vehicle.NotFound");
    }

    private static Vehicle CreateTestVehicle()
    {
        var brand = Brand.Create("BMW").Value;
        var model = Model.Create("X5", 2024, brand.Id).Value;
        var price = Price.Create(50000, "USD").Value;

        return Vehicle.Create(
            "WBA3A5C59DF123456",
            brand.Id,
            model.Id,
            2024,
            price,
            0,
            "Black",
            FuelType.Gasoline,
            TransmissionType.Automatic,
            3000,
            300,
            4,
            5,
            "Test").Value;
    }
}