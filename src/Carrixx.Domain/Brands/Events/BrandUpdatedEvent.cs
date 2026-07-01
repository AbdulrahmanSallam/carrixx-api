using Carrixx.Domain.Common;

namespace Carrixx.Domain.Brands.Events;

public sealed class BrandUpdatedEvent : DomainEvent
{
    public Guid BrandId { get; }
    public string BrandName { get; }
    public Dictionary<string, object> ChangedProperties { get; }

    public BrandUpdatedEvent(Guid brandId, string brandName, Dictionary<string, object> changedProperties, Guid? userId = null)
        : base(userId)
    {
        BrandId = brandId;
        BrandName = brandName;
        ChangedProperties = changedProperties;
    }
}