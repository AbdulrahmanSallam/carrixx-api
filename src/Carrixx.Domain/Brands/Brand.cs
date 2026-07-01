using Carrixx.Domain.Brands.Events;
using Carrixx.Domain.Common;
using Carrixx.Domain.Common.Events;
using Carrixx.Domain.Models;
using Carrixx.Domain.Vehicles;
using ErrorOr;
using Throw;

namespace Carrixx.Domain.Brands;

public sealed class Brand : Entity
{
    public string Name { get; private set; }
    public string? LogoUrl { get; private set; }
    public string? CountryOfOrigin { get; private set; }
    public string? Description { get; private set; }
    public bool IsActive { get; private set; }

    private readonly List<Model> _models = new();
    public IReadOnlyCollection<Model> Models => _models.AsReadOnly();

    private readonly List<Vehicle> _vehicles = new();
    public IReadOnlyCollection<Vehicle> Vehicles => _vehicles.AsReadOnly();

    private Brand() { }

    private Brand(string name, string? logoUrl, string? countryOfOrigin, string? description)
    {
        Name = name;
        LogoUrl = logoUrl;
        CountryOfOrigin = countryOfOrigin;
        Description = description;
        IsActive = true;
    }

    public static ErrorOr<Brand> Create(string name, string? logoUrl = null, string? countryOfOrigin = null, string? description = null)
    {
        var errors = new List<Error>();

        if (string.IsNullOrWhiteSpace(name))
            errors.Add(Error.Validation("Brand.Name", "Brand name is required"));
        if (name?.Length > 100)
            errors.Add(Error.Validation("Brand.Name", "Brand name cannot exceed 100 characters"));

        if (errors.Any())
            return errors;

        var brand = new Brand(name.Trim(), logoUrl?.Trim(), countryOfOrigin?.Trim(), description?.Trim());
        brand.AddDomainEvent(new BrandCreatedEvent(brand.Id, brand.Name, brand.CountryOfOrigin));
        return brand;
    }

    public static Brand CreateOrThrow(string name, string? logoUrl = null, string? countryOfOrigin = null, string? description = null)
    {
        name.ThrowIfNull().IfWhiteSpace();
        name.Throw().IfCountGreaterThan(100);

        var brand = new Brand(name.Trim(), logoUrl?.Trim(), countryOfOrigin?.Trim(), description?.Trim());
        brand.AddDomainEvent(new BrandCreatedEvent(brand.Id, brand.Name, brand.CountryOfOrigin));
        return brand;
    }

    public ErrorOr<Success> Update(string name, string? logoUrl, string? countryOfOrigin, string? description)
    {
        var changedProperties = new Dictionary<string, object>();

        if (!string.IsNullOrWhiteSpace(name) && name != Name)
        {
            if (name.Length > 100)
                return Error.Validation("Brand.Name", "Brand name cannot exceed 100 characters");
            changedProperties.Add("Name", new { Old = Name, New = name });
            Name = name.Trim();
        }

        if (logoUrl != LogoUrl)
        {
            changedProperties.Add("LogoUrl", new { Old = LogoUrl, New = logoUrl });
            LogoUrl = logoUrl?.Trim();
        }

        if (countryOfOrigin != CountryOfOrigin)
        {
            changedProperties.Add("CountryOfOrigin", new { Old = CountryOfOrigin, New = countryOfOrigin });
            CountryOfOrigin = countryOfOrigin?.Trim();
        }

        if (description != Description)
        {
            changedProperties.Add("Description", new { Old = Description, New = description });
            Description = description?.Trim();
        }

        if (changedProperties.Any())
        {
            UpdateTimestamp();
            AddDomainEvent(new BrandUpdatedEvent(Id, Name, changedProperties));
        }

        return Result.Success;
    }

    public ErrorOr<Success> Deactivate()
    {
        if (!IsActive)
            return Error.Conflict("Brand.AlreadyDeactivated", "Brand is already deactivated");

        IsActive = false;
        UpdateTimestamp();
        return Result.Success;
    }

    public ErrorOr<Success> Activate()
    {
        if (IsActive)
            return Error.Conflict("Brand.AlreadyActive", "Brand is already active");

        IsActive = true;
        UpdateTimestamp();
        return Result.Success;
    }

    public void UpdateLogo(string logoUrl)
    {
        logoUrl.ThrowIfNull().IfWhiteSpace();
        LogoUrl = logoUrl.Trim();
        UpdateTimestamp();
    }
}