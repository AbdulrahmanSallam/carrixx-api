using ErrorOr;
using Throw;

namespace Carrixx.Domain.Common.ValueObjects;

public sealed class Address : IEquatable<Address>
{
    public string Street { get; }
    public string City { get; }
    public string State { get; }
    public string ZipCode { get; }
    public string Country { get; }

    private Address(string street, string city, string state, string zipCode, string country)
    {
        Street = street;
        City = city;
        State = state;
        ZipCode = zipCode;
        Country = country;
    }

    public static ErrorOr<Address> Create(string street, string city, string state, string zipCode, string country)
    {
        var errors = new List<Error>();

        if (string.IsNullOrWhiteSpace(street))
            errors.Add(Error.Validation("Address.Street", "Street is required"));

        if (string.IsNullOrWhiteSpace(city))
            errors.Add(Error.Validation("Address.City", "City is required"));

        if (string.IsNullOrWhiteSpace(state))
            errors.Add(Error.Validation("Address.State", "State is required"));

        if (string.IsNullOrWhiteSpace(zipCode))
            errors.Add(Error.Validation("Address.ZipCode", "Zip code is required"));

        if (string.IsNullOrWhiteSpace(country))
            errors.Add(Error.Validation("Address.Country", "Country is required"));

        if (errors.Any())
            return errors;

        return new Address(street.Trim(), city.Trim(), state.Trim(), zipCode.Trim(), country.Trim());
    }

    public static Address CreateOrThrow(string street, string city, string state, string zipCode, string country)
    {
        street.ThrowIfNull().IfWhiteSpace();
        city.ThrowIfNull().IfWhiteSpace();
        state.ThrowIfNull().IfWhiteSpace();
        zipCode.ThrowIfNull().IfWhiteSpace();
        country.ThrowIfNull().IfWhiteSpace();

        return new Address(street.Trim(), city.Trim(), state.Trim(), zipCode.Trim(), country.Trim());
    }

    public bool Equals(Address? other)
    {
        if (other is null) return false;
        return Street == other.Street &&
               City == other.City &&
               State == other.State &&
               ZipCode == other.ZipCode &&
               Country == other.Country;
    }

    public override bool Equals(object? obj) => obj is Address other && Equals(other);
    public override int GetHashCode() => HashCode.Combine(Street, City, State, ZipCode, Country);
    public override string ToString() => $"{Street}, {City}, {State} {ZipCode}, {Country}";
}