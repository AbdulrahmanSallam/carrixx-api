using Carrixx.Application.Common.Interfaces;
using ErrorOr;

namespace Carrixx.Application.Common;

public abstract class BaseHandler
{
    protected readonly ICurrentUserService CurrentUserService;

    protected BaseHandler(ICurrentUserService currentUserService)
    {
        CurrentUserService = currentUserService;
    }

    protected ErrorOr<Guid> GetCurrentUserId()
    {
        if (!CurrentUserService.IsAuthenticated || CurrentUserService.UserId is null)
            return Error.Unauthorized("Auth.Required", "User must be authenticated");

        return CurrentUserService.UserId.Value;
    }

    protected bool IsAdmin() => CurrentUserService.IsInRole("Admin");
    protected bool IsSalesManager() => CurrentUserService.IsInRole("Sales Manager");
    protected bool IsInventoryManager() => CurrentUserService.IsInRole("Inventory Manager");
    protected bool IsSalesPerson() => CurrentUserService.IsInRole("Sales Person");
}