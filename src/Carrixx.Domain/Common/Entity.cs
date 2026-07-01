using ErrorOr;

namespace Carrixx.Domain.Common;

public abstract class Entity
{
    private readonly List<DomainEvent> _domainEvents = new();

    public Guid Id { get; protected set; }
    public DateTime CreatedAt { get; protected set; }
    public DateTime? UpdatedAt { get; protected set; }
    public bool IsDeleted { get; protected set; }
    public byte[] RowVersion { get; protected set; } = Array.Empty<byte>();

    public IReadOnlyCollection<DomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    protected Entity()
    {
        Id = Guid.NewGuid();
        CreatedAt = DateTime.UtcNow;
        IsDeleted = false;
    }

    protected Entity(Guid id)
    {
        Id = id;
        CreatedAt = DateTime.UtcNow;
        IsDeleted = false;
    }

    protected void AddDomainEvent(DomainEvent domainEvent)
    {
        _domainEvents.Add(domainEvent);
    }

    public void RemoveDomainEvent(DomainEvent domainEvent)
    {
        _domainEvents.Remove(domainEvent);
    }

    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }

    protected void UpdateTimestamp()
    {
        UpdatedAt = DateTime.UtcNow;
    }

    public ErrorOr<Success> MarkAsDeleted()
    {
        if (IsDeleted)
        {
            return Error.Conflict(
                code: "Entity.AlreadyDeleted",
                description: "Entity is already deleted");
        }

        IsDeleted = true;
        UpdateTimestamp();
        return Result.Success;
    }

    public ErrorOr<Success> Restore()
    {
        if (!IsDeleted)
        {
            return Error.Conflict(
                code: "Entity.NotDeleted",
                description: "Entity is not deleted");
        }

        IsDeleted = false;
        UpdateTimestamp();
        return Result.Success;
    }
}