using MediatR;

namespace Carrixx.Domain.Common;

public abstract class DomainEvent : INotification
{
    public Guid EventId { get; }
    public DateTime OccurredOn { get; }
    public Guid? UserId { get; }
    public string EventType { get; }

    protected DomainEvent(Guid? userId = null)
    {
        EventId = Guid.NewGuid();
        OccurredOn = DateTime.UtcNow;
        UserId = userId;
        EventType = GetType().Name;
    }
}