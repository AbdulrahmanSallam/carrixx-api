using Carrixx.Domain.Enums;
using Carrixx.Domain.Users;
using FluentAssertions;

namespace Carrixx.Domain.Tests.Users;

public class UserTests
{
    [Fact]
    public void Create_WithValidData_ShouldReturnUser()
    {
        // Arrange
        var firstName = "John";
        var lastName = "Doe";
        var email = "john@example.com";
        var role = UserRole.Customer;

        // Act
        var result = User.Create(firstName, lastName, email, role);

        // Assert
        result.IsError.Should().BeFalse();
        result.Value.FirstName.Should().Be(firstName);
        result.Value.LastName.Should().Be(lastName);
        result.Value.Email.Should().Be(email.ToLower());
        result.Value.Role.Should().Be(role);
        result.Value.IsActive.Should().BeTrue();
        result.Value.DomainEvents.Should().HaveCount(1);
    }

    [Fact]
    public void Create_WithEmptyFirstName_ShouldReturnError()
    {
        // Arrange
        var firstName = "";
        var lastName = "Doe";
        var email = "john@example.com";
        var role = UserRole.Customer;

        // Act
        var result = User.Create(firstName, lastName, email, role);

        // Assert
        result.IsError.Should().BeTrue();
        result.Errors.Should().Contain(e => e.Code == "User.FirstName");
    }

    [Fact]
    public void Create_WithEmptyLastName_ShouldReturnError()
    {
        // Arrange
        var firstName = "John";
        var lastName = "";
        var email = "john@example.com";
        var role = UserRole.Customer;

        // Act
        var result = User.Create(firstName, lastName, email, role);

        // Assert
        result.IsError.Should().BeTrue();
        result.Errors.Should().Contain(e => e.Code == "User.LastName");
    }

    [Fact]
    public void Create_WithEmptyEmail_ShouldReturnError()
    {
        // Arrange
        var firstName = "John";
        var lastName = "Doe";
        var email = "";
        var role = UserRole.Customer;

        // Act
        var result = User.Create(firstName, lastName, email, role);

        // Assert
        result.IsError.Should().BeTrue();
        result.Errors.Should().Contain(e => e.Code == "User.Email");
    }

    [Fact]
    public void Create_WithLongFirstName_ShouldReturnError()
    {
        // Arrange
        var firstName = new string('A', 51);
        var lastName = "Doe";
        var email = "john@example.com";
        var role = UserRole.Customer;

        // Act
        var result = User.Create(firstName, lastName, email, role);

        // Assert
        result.IsError.Should().BeTrue();
        result.Errors.Should().Contain(e => e.Code == "User.FirstName");
    }

    [Fact]
    public void Deactivate_WhenActive_ShouldDeactivate()
    {
        // Arrange
        var user = User.Create("John", "Doe", "john@example.com", UserRole.Customer).Value;

        // Act
        var result = user.Deactivate();

        // Assert
        result.IsError.Should().BeFalse();
        user.IsActive.Should().BeFalse();
        user.DomainEvents.Should().HaveCount(2); // Created + Deactivated
    }

    [Fact]
    public void Deactivate_WhenAlreadyDeactivated_ShouldReturnError()
    {
        // Arrange
        var user = User.Create("John", "Doe", "john@example.com", UserRole.Customer).Value;
        user.Deactivate();

        // Act
        var result = user.Deactivate();

        // Assert
        result.IsError.Should().BeTrue();
        result.Errors.Should().Contain(e => e.Code == "User.AlreadyDeactivated");
    }

    [Fact]
    public void FullName_ShouldReturnCorrectFullName()
    {
        // Arrange
        var user = User.Create("John", "Doe", "john@example.com", UserRole.Customer).Value;

        // Assert
        user.FullName.Should().Be("John Doe");
    }
}