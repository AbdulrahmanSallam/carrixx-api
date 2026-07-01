using Carrixx.Domain.Brands;
using Carrixx.Domain.Common;
using Carrixx.Domain.Vehicles;
using ErrorOr;
using Throw;

namespace Carrixx.Domain.Models;

public sealed class Model : Entity
{
    public string Name { get; private set; }
    public int Year { get; private set; }
    public Guid BrandId { get; private set; }
    public string? BodyType { get; private set; }
    public bool IsActive { get; private set; }

    public Brand Brand { get; private set; } = null!;

    private readonly List<Vehicle> _vehicles = new();
    public IReadOnlyCollection<Vehicle> Vehicles => _vehicles.AsReadOnly();

    private Model() { }

    private Model(string name, int year, Guid brandId, string? bodyType)
    {
        Name = name;
        Year = year;
        BrandId = brandId;
        BodyType = bodyType;
        IsActive = true;
    }

    public static ErrorOr<Model> Create(string name, int year, Guid brandId, string? bodyType = null)
    {
        var errors = new List<Error>();

        if (string.IsNullOrWhiteSpace(name))
            errors.Add(Error.Validation("Model.Name", "Model name is required"));
        if (name?.Length > 100)
            errors.Add(Error.Validation("Model.Name", "Model name cannot exceed 100 characters"));
        if (year < 1886 || year > DateTime.UtcNow.Year + 2)
            errors.Add(Error.Validation("Model.Year", $"Year must be between 1886 and {DateTime.UtcNow.Year + 2}"));
        if (brandId == Guid.Empty)
            errors.Add(Error.Validation("Model.BrandId", "Brand is required"));

        if (errors.Any())
            return errors;

        return new Model(name.Trim(), year, brandId, bodyType?.Trim());
    }

    public static Model CreateOrThrow(string name, int year, Guid brandId, string? bodyType = null)
    {
        name.ThrowIfNull().IfWhiteSpace();
        name.Throw().IfCountGreaterThan(100);
        year.Throw().IfLessThan(1886).IfGreaterThan(DateTime.UtcNow.Year + 2);
        brandId.Throw().IfDefault();

        return new Model(name.Trim(), year, brandId, bodyType?.Trim());
    }

    public ErrorOr<Success> Update(string name, int year, string? bodyType)
    {
        if (!string.IsNullOrWhiteSpace(name))
        {
            if (name.Length > 100)
                return Error.Validation("Model.Name", "Model name cannot exceed 100 characters");
            Name = name.Trim();
        }

        if (year >= 1886 && year <= DateTime.UtcNow.Year + 2)
            Year = year;
        else
            return Error.Validation("Model.Year", $"Year must be between 1886 and {DateTime.UtcNow.Year + 2}");

        BodyType = bodyType?.Trim() ?? BodyType;
        UpdateTimestamp();
        return Result.Success;
    }

    public ErrorOr<Success> Deactivate()
    {
        if (!IsActive)
            return Error.Conflict("Model.AlreadyDeactivated", "Model is already deactivated");

        IsActive = false;
        UpdateTimestamp();
        return Result.Success;
    }
}