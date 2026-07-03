using Carrixx.Application.Authentication.Commands.Login;
using Carrixx.Application.Tests.TestHelpers;
using Carrixx.Domain.Users;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Moq;

namespace Carrixx.Application.Tests.Authentication;

public class LoginCommandHandlerTests
{
    private readonly Mock<UserManager<User>> _userManagerMock;
    private readonly Mock<SignInManager<User>> _signInManagerMock;
    private readonly LoginCommandHandler _handler;

    public LoginCommandHandlerTests()
    {
        _userManagerMock = MockUserManager();
        _signInManagerMock = MockSignInManager(_userManagerMock.Object);

        _handler = new LoginCommandHandler(
            TestUtils.CreateCurrentUserService().Object,
            _signInManagerMock.Object,
            _userManagerMock.Object);
    }

    [Fact]
    public async Task Handle_WithValidCredentials_ShouldReturnUser()
    {
        // Arrange
        var email = "john@example.com";
        var password = "Password123!";
        var user = User.Create("John", "Doe", email, UserRole.Customer).Value;
        var command = new LoginCommand(email, password);

        _userManagerMock.Setup(x => x.FindByEmailAsync(email))
            .ReturnsAsync(user);
        _signInManagerMock.Setup(x => x.CheckPasswordSignInAsync(user, password, false))
            .ReturnsAsync(SignInResult.Success);
        _userManagerMock.Setup(x => x.UpdateAsync(It.IsAny<User>()))
            .ReturnsAsync(IdentityResult.Success);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsError.Should().BeFalse();
        result.Value.Email.Should().Be(email);
        result.Value.LastLoginAt.Should().NotBeNull();
    }

    [Fact]
    public async Task Handle_WithInvalidCredentials_ShouldReturnError()
    {
        // Arrange
        var email = "john@example.com";
        var password = "WrongPassword";
        var user = User.Create("John", "Doe", email, UserRole.Customer).Value;
        var command = new LoginCommand(email, password);

        _userManagerMock.Setup(x => x.FindByEmailAsync(email))
            .ReturnsAsync(user);
        _signInManagerMock.Setup(x => x.CheckPasswordSignInAsync(user, password, false))
            .ReturnsAsync(SignInResult.Failed);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsError.Should().BeTrue();
        result.Errors.Should().Contain(e => e.Code == "Auth.InvalidCredentials");
    }

    [Fact]
    public async Task Handle_WithDeactivatedUser_ShouldReturnError()
    {
        // Arrange
        var email = "john@example.com";
        var password = "Password123!";
        var user = User.Create("John", "Doe", email, UserRole.Customer).Value;
        user.Deactivate();
        var command = new LoginCommand(email, password);

        _userManagerMock.Setup(x => x.FindByEmailAsync(email))
            .ReturnsAsync(user);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsError.Should().BeTrue();
        result.Errors.Should().Contain(e => e.Code == "Auth.UserDeactivated");
    }

    [Fact]
    public async Task Handle_WithNonExistentUser_ShouldReturnError()
    {
        // Arrange
        var email = "nonexistent@example.com";
        var command = new LoginCommand(email, "Password123!");

        _userManagerMock.Setup(x => x.FindByEmailAsync(email))
            .ReturnsAsync((User?)null);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsError.Should().BeTrue();
        result.Errors.Should().Contain(e => e.Code == "Auth.InvalidCredentials");
    }

    private static Mock<UserManager<User>> MockUserManager()
    {
        return new Mock<UserManager<User>>(
            new Mock<IUserStore<User>>().Object,
            null!, null!, null!, null!, null!, null!, null!, null!);
    }

    private static Mock<SignInManager<User>> MockSignInManager(UserManager<User> userManager)
    {
        return new Mock<SignInManager<User>>(
            userManager,
            new Mock<IHttpContextAccessor>().Object,
            new Mock<IUserClaimsPrincipalFactory<User>>().Object,
            null!, null!, null!, null!);
    }
}