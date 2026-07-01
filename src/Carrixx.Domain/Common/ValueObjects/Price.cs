using ErrorOr;
using Throw;

namespace Carrixx.Domain.Common.ValueObjects;

public sealed class Price : IEquatable<Price>
{
    public decimal Amount { get; }
    public string Currency { get; }

    private Price(decimal amount, string currency)
    {
        Amount = amount;
        Currency = currency;
    }

    public static ErrorOr<Price> Create(decimal amount, string currency = "USD")
    {
        var errors = new List<Error>();

        if (amount < 0)
            errors.Add(Error.Validation("Price.Amount", "Price cannot be negative"));

        if (amount > 10_000_000)
            errors.Add(Error.Validation("Price.Amount", "Price cannot exceed 10 million"));

        if (string.IsNullOrWhiteSpace(currency))
            errors.Add(Error.Validation("Price.Currency", "Currency is required"));

        if (currency?.Length != 3)
            errors.Add(Error.Validation("Price.Currency", "Currency must be 3 characters"));

        if (errors.Any())
            return errors;

        return new Price(amount, currency.ToUpperInvariant());
    }

    public static Price CreateOrThrow(decimal amount, string currency = "USD")
    {
        amount.Throw().IfLessThan(0);
        amount.Throw().IfGreaterThan(10_000_000);
        currency.ThrowIfNull().IfWhiteSpace();
        currency.Throw().IfLengthNotEquals(3);

        return new Price(amount, currency.ToUpperInvariant());
    }

    public Price ApplyDiscount(decimal discountPercentage)
    {
        discountPercentage.Throw().IfLessThan(0).IfGreaterThan(100);
        var discountAmount = Amount * (discountPercentage / 100);
        return new Price(Amount - discountAmount, Currency);
    }

    public Price AddTax(decimal taxPercentage)
    {
        taxPercentage.Throw().IfLessThan(0).IfGreaterThan(100);
        var taxAmount = Amount * (taxPercentage / 100);
        return new Price(Amount + taxAmount, Currency);
    }

    public bool Equals(Price? other)
    {
        if (other is null) return false;
        return Amount == other.Amount && Currency == other.Currency;
    }

    public override bool Equals(object? obj) => obj is Price other && Equals(other);
    public override int GetHashCode() => HashCode.Combine(Amount, Currency);
    public override string ToString() => $"{Amount:C} {Currency}";

    public static bool operator >(Price left, Price right) => left.Amount > right.Amount;
    public static bool operator <(Price left, Price right) => left.Amount < right.Amount;
    public static bool operator >=(Price left, Price right) => left.Amount >= right.Amount;
    public static bool operator <=(Price left, Price right) => left.Amount <= right.Amount;
}