using Carrixx.Domain.Common.ValueObjects;
using FluentAssertions;

namespace Carrixx.Domain.Tests.ValueObjects;

public class ContactInfoTests
{
    [Fact]
    public void Create_WithValidData_ShouldReturnContactInfo()
    {
        // Act
        var result = ContactInfo.Create("john@example.com", "+1234567890");

        // Assert
        result.IsError.Should().BeFalse();
        result.Value.Email.Should().Be("john@example.com");
        result.Value.PhoneNumber.Should().Be("+1234567890");
    }

    [Fact]
    public void Create_WithInvalidEmail_ShouldReturnError()
    {
        // Act
        var result = ContactInfo.Create("invalid-email", "+1234567890");

        // Assert
        result.IsError.Should().BeTrue();
        result.Errors.Should().Contain(e => e.Code == "ContactInfo.Email");
    }

    [Fact]
    public void Create_WithInvalidPhoneNumber_ShouldReturnError()
    {
        // Act
        var result = ContactInfo.Create("john@example.com", "abc");

        // Assert
        result.IsError.Should().BeTrue();
        result.Errors.Should().Contain(e => e.Code == "ContactInfo.PhoneNumber");
    }
}