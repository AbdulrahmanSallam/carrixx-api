using ErrorOr;

namespace Carrixx.Domain.Users;

public static class UserErrors
{
    public static readonly Error InvalidEmail = Error.Validation(
        code: "User.InvalidEmail",
        description: "Invalid email format");

    public static readonly Error InvalidName = Error.Validation(
        code: "User.InvalidName",
        description: "Name cannot be empty");

    public static readonly Error NotFound = Error.NotFound(
        code: "User.NotFound",
        description: "User not found");

    public static readonly Error AlreadyExists = Error.Conflict(
        code: "User.AlreadyExists",
        description: "User already exists");

    public static readonly Error InvalidCredentials = Error.Unauthorized(
        code: "User.InvalidCredentials",
        description: "Invalid email or password");

    public static readonly Error Deactivated = Error.Forbidden(
        code: "User.Deactivated",
        description: "User account is deactivated");

    public static readonly Error InvalidPassword = Error.Validation(
        code: "User.InvalidPassword",
        description: "Password does not meet requirements");

    public static readonly Error UnauthorizedRoleChange = Error.Forbidden(
        code: "User.UnauthorizedRoleChange",
        description: "You are not authorized to change this user's role");
}