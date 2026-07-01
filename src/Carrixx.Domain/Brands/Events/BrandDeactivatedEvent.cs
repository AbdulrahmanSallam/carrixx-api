namespace Carrixx.Domain.Common.Events;

public sealed class BrandDeactivatedEvent : DomainEvent
{
    public Guid BrandId { get; }
    public string BrandName { get; }
    public int AffectedVehiclesCount { get; }

    public BrandDeactivatedEvent(Guid brandId, string brandName, int affectedVehiclesCount, Guid? userId = null)
        : base(userId)
    {
        BrandId = brandId;
        BrandName = brandName;
        AffectedVehiclesCount = affectedVehiclesCount;
    }
}
