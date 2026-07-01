using Carrixx.Domain.Common;
using Carrixx.Domain.Common.Events;
using Carrixx.Domain.Features.Events;
using ErrorOr;
using Throw;

namespace Carrixx.Domain.Features;

public sealed class Feature : Entity
{
    public string Name { get; private set; }
    public string? Description { get; private set; }
    public string Category { get; private set; }
    public bool IsActive { get; private set; }

    private readonly List<VehicleFeature> _vehicleFeatures = new();
    public IReadOnlyCollection<VehicleFeature> VehicleFeatures => _vehicleFeatures.AsReadOnly();

    private Feature() { }

    private Feature(string name, string? description, string category)
    {
        Name = name;
        Description = description;
        Category = category;
        IsActive = true;
    }

    public static ErrorOr<Feature> Create(string name, string? description, string category)
    {
        var errors = new List<Error>();

        if (string.IsNullOrWhiteSpace(name))
            errors.Add(Error.Validation("Feature.Name", "Feature name is required"));
        if (name?.Length > 100)
            errors.Add(Error.Validation("Feature.Name", "Feature name cannot exceed 100 characters"));
        if (string.IsNullOrWhiteSpace(category))
            errors.Add(Error.Validation("Feature.Category", "Category is required"));
        if (category?.Length > 50)
            errors.Add(Error.Validation("Feature.Category", "Category cannot exceed 50 characters"));

        if (errors.Any())
            return errors;

        var feature = new Feature(name.Trim(), description?.Trim(), category.Trim());
        feature.AddDomainEvent(new FeatureCreatedEvent(feature.Id, feature.Name, feature.Category));
        return feature;
    }

    public static Feature CreateOrThrow(string name, string? description, string category)
    {
        name.ThrowIfNull().IfWhiteSpace();
        category.ThrowIfNull().IfWhiteSpace();
        name.Throw().IfCountGreaterThan(100);
        category.Throw().IfCountGreaterThan(50);

        var feature = new Feature(name.Trim(), description?.Trim(), category.Trim());
        feature.AddDomainEvent(new FeatureCreatedEvent(feature.Id, feature.Name, feature.Category));
        return feature;
    }

    public ErrorOr<Success> Update(string name, string? description, string category)
    {
        var changedProperties = new Dictionary<string, object>();

        if (!string.IsNullOrWhiteSpace(name) && name != Name)
        {
            if (name.Length > 100)
                return Error.Validation("Feature.Name", "Feature name cannot exceed 100 characters");
            changedProperties.Add("Name", new { Old = Name, New = name });
            Name = name.Trim();
        }

        if (description != Description)
        {
            changedProperties.Add("Description", new { Old = Description, New = description });
            Description = description?.Trim();
        }

        if (!string.IsNullOrWhiteSpace(category) && category != Category)
        {
            if (category.Length > 50)
                return Error.Validation("Feature.Category", "Category cannot exceed 50 characters");
            changedProperties.Add("Category", new { Old = Category, New = category });
            Category = category.Trim();
        }

        if (changedProperties.Any())
        {
            UpdateTimestamp();
            AddDomainEvent(new FeatureUpdatedEvent(Id, Name, changedProperties));
        }

        return Result.Success;
    }

    public ErrorOr<Success> Deactivate()
    {
        if (!IsActive)
            return Error.Conflict("Feature.AlreadyDeactivated", "Feature is already deactivated");
        IsActive = false;
        UpdateTimestamp();
        return Result.Success;
    }

    public ErrorOr<Success> Activate()
    {
        if (IsActive)
            return Error.Conflict("Feature.AlreadyActive", "Feature is already active");
        IsActive = true;
        UpdateTimestamp();
        return Result.Success;
    }
}