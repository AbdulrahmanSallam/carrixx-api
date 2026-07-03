using Carrixx.Application.Common.Interfaces;
using Carrixx.Application.Tests.TestHelpers;
using Carrixx.Application.Vehicles.Commands.Create;
using Carrixx.Domain.Brands;
using Carrixx.Domain.Vehicles;
using FluentAssertions;
using Moq;

namespace Carrixx.Application.Tests.Vehicles;

public class CreateVehicleCommandHandlerTests
{
    private readonly Mock<IVehicleRepository> _vehicleRepositoryMock;
    private readonly Mock<IBrandRepository> _brandRepositoryMock;
    private readonly Mock<IModelRepository> _modelRepositoryMock;
    private readonly Mock<IFeatureRepository> _featureRepositoryMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly CreateVehicleCommandHandler _handler;

    public CreateVehicleCommandHandlerTests()
    {
        _vehicleRepositoryMock = new Mock<IVehicleRepository>();
        _brandRepositoryMock = new Mock<IBrandRepository>();
        _modelRepositoryMock = new Mock<IModelRepository>();
        _featureRepositoryMock = new Mock<IFeatureRepository>();
        _unitOfWorkMock = TestUtils.CreateUnitOfWork();

        _handler = new CreateVehicleCommandHandler(
            TestUtils.CreateCurrentUserService(role: "Admin").Object,
            _vehicleRepositoryMock.Object,
            _brandRepositoryMock.Object,
            _modelRepositoryMock.Object,
            _featureRepositoryMock.Object,
            _unitOfWorkMock.Object);
    }

    [Fact]
    public async Task Handle_WithValidData_ShouldCreateVehicle()
    {
        // Arrange
        var brandId = Guid.NewGuid();
        var modelId = Guid.NewGuid();
        var brand = Brand.Create("BMW").Value;
        var command = new CreateVehicleCommand(
            "WBA3A5C59DF123456",
            brandId,
            modelId,
            2024,
            25000,
            "USD",
            0,
            "Red",
            "Gasoline",
            "Automatic",
            2000,
            200,
            4,
            5,
            null,
            null);

        _vehicleRepositoryMock.Setup(x => x.ExistsByVinAsync(command.VIN, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _brandRepositoryMock.Setup(x => x.GetByIdAsync(brandId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(brand);
        _modelRepositoryMock.Setup(x => x.ExistsAsync(modelId, brandId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _vehicleRepositoryMock.Setup(x => x.GetByIdWithDetailsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Vehicle?)null);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsError.Should().BeFalse();
        result.Value.VIN.Should().Be("WBA3A5C59DF123456");
        _vehicleRepositoryMock.Verify(x => x.Add(It.IsAny<Vehicle>()), Times.Once);
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithExistingVin_ShouldReturnError()
    {
        // Arrange
        var command = new CreateVehicleCommand(
            "WBA3A5C59DF123456",
            Guid.NewGuid(),
            Guid.NewGuid(),
            2024,
            25000,
            "USD",
            0,
            "Red",
            "Gasoline",
            "Automatic",
            2000,
            200,
            4,
            5,
            null,
            null);

        _vehicleRepositoryMock.Setup(x => x.ExistsByVinAsync(command.VIN, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsError.Should().BeTrue();
        result.Errors.Should().Contain(e => e.Code == "Vehicle.VINExists");
        _vehicleRepositoryMock.Verify(x => x.Add(It.IsAny<Vehicle>()), Times.Never);
    }

    [Fact]
    public async Task Handle_WithNonExistentBrand_ShouldReturnError()
    {
        // Arrange
        var brandId = Guid.NewGuid();
        var command = new CreateVehicleCommand(
            "WBA3A5C59DF123456",
            brandId,
            Guid.NewGuid(),
            2024,
            25000,
            "USD",
            0,
            "Red",
            "Gasoline",
            "Automatic",
            2000,
            200,
            4,
            5,
            null,
            null);

        _vehicleRepositoryMock.Setup(x => x.ExistsByVinAsync(command.VIN, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _brandRepositoryMock.Setup(x => x.GetByIdAsync(brandId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Brand?)null);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsError.Should().BeTrue();
        result.Errors.Should().Contain(e => e.Code == "Brand.NotFound");
    }
}