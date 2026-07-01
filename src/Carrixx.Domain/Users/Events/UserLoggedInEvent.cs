using Carrixx.Domain.Common;

namespace Carrixx.Domain.Users.Events;

public sealed class UserLoggedInEvent : DomainEvent
{
    public Guid UserId { get; }
    public string Email { get; }

    public UserLoggedInEvent(Guid userId, string email)
        : base(userId)
    {
        UserId = userId;
        Email = email;
    }
}