using ErrorOr;

namespace Carrixx.Domain.Features;

public static class FeatureErrors
{
    public static readonly Error NotFound = Error.NotFound(
        code: "Feature.NotFound",
        description: "Feature not found");

    public static readonly Error InvalidName = Error.Validation(
        code: "Feature.InvalidName",
        description: "Feature name cannot be empty");

    public static readonly Error InvalidCategory = Error.Validation(
        code: "Feature.InvalidCategory",
        description: "Category is required");
}