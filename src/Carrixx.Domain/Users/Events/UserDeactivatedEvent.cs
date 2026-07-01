using Carrixx.Domain.Common;

namespace Carrixx.Domain.Users.Events;

public sealed class UserDeactivatedEvent : DomainEvent
{
    public Guid UserId { get; }
    public string Email { get; }

    public UserDeactivatedEvent(Guid userId, string email, Guid? deactivatedByUserId = null)
        : base(deactivatedByUserId)
    {
        UserId = userId;
        Email = email;
    }
}