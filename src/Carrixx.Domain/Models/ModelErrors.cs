using ErrorOr;

namespace Carrixx.Domain.Models;


public static class ModelErrors
{

    public static Error ModelNotFound => Error.NotFound(
            code: "Model.NotFound",
            description: "Model not found");

    public static Error InvalidModelName => Error.Validation(
        code: "Model.InvalidName",
        description: "Model name cannot be empty");

    public static Error InvalidYear => Error.Validation(
        code: "Model.InvalidYear",
        description: "Invalid model year");

}