using Carrixx.Domain.Common.ValueObjects;
using FluentAssertions;

namespace Carrixx.Domain.Tests.ValueObjects;

public class PriceTests
{
    [Fact]
    public void Create_WithValidData_ShouldReturnPrice()
    {
        // Act
        var result = Price.Create(100, "USD");

        // Assert
        result.IsError.Should().BeFalse();
        result.Value.Amount.Should().Be(100);
        result.Value.Currency.Should().Be("USD");
    }

    [Fact]
    public void Create_WithNegativeAmount_ShouldReturnError()
    {
        // Act
        var result = Price.Create(-1, "USD");

        // Assert
        result.IsError.Should().BeTrue();
        result.Errors.Should().Contain(e => e.Code == "Price.Amount");
    }

    [Fact]
    public void Create_WithAmountExceedingMax_ShouldReturnError()
    {
        // Act
        var result = Price.Create(10_000_001, "USD");

        // Assert
        result.IsError.Should().BeTrue();
        result.Errors.Should().Contain(e => e.Code == "Price.Amount");
    }

    [Fact]
    public void Create_WithInvalidCurrencyLength_ShouldReturnError()
    {
        // Act
        var result = Price.Create(100, "US");

        // Assert
        result.IsError.Should().BeTrue();
        result.Errors.Should().Contain(e => e.Code == "Price.Currency");
    }

    [Fact]
    public void ApplyDiscount_ShouldReducePrice()
    {
        // Arrange
        var price = Price.Create(100, "USD").Value;

        // Act
        var discountedPrice = price.ApplyDiscount(10);

        // Assert
        discountedPrice.Amount.Should().Be(90);
    }
}