using ErrorOr;

namespace Carrixx.Domain.TestDrives;

public static class TestDriveErrors
{
    public static readonly Error NotFound = Error.NotFound(
        code: "TestDrive.NotFound",
        description: "Test drive not found");

    public static readonly Error InvalidDate = Error.Validation(
        code: "TestDrive.InvalidDate",
        description: "Scheduled date must be in the future");

    public static readonly Error AlreadyCompleted = Error.Conflict(
        code: "TestDrive.AlreadyCompleted",
        description: "Test drive is already completed");

    public static readonly Error AlreadyCancelled = Error.Conflict(
        code: "TestDrive.AlreadyCancelled",
        description: "Test drive is already cancelled");
}