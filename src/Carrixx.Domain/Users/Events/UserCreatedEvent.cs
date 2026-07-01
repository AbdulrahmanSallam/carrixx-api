using Carrixx.Domain.Common;

namespace Carrixx.Domain.Users.Events;

public sealed class UserCreatedEvent : DomainEvent
{
    public Guid UserId { get; }
    public string Email { get; }
    public string FullName { get; }
    public string Role { get; }

    public UserCreatedEvent(Guid userId, string email, string fullName, string role, Guid? createdByUserId = null)
        : base(createdByUserId)
    {
        UserId = userId;
        Email = email;
        FullName = fullName;
        Role = role;
    }
}