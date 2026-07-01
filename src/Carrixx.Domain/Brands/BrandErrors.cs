using ErrorOr;

namespace Carrixx.Domain.Brands;

public static class BrandErrors
{
    public static readonly Error NotFound = Error.NotFound(
        code: "Brand.NotFound",
        description: "Brand not found");

    public static readonly Error AlreadyExists = Error.Conflict(
        code: "Brand.AlreadyExists",
        description: "Brand already exists");

    public static readonly Error InvalidName = Error.Validation(
        code: "Brand.InvalidName",
        description: "Brand name cannot be empty");
}