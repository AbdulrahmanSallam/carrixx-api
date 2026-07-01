namespace Carrixx.Domain.Common.Events;

public sealed class BrandLogoUpdatedEvent : DomainEvent
{
    public Guid BrandId { get; }
    public string BrandName { get; }
    public string? OldLogoUrl { get; }
    public string NewLogoUrl { get; }

    public BrandLogoUpdatedEvent(Guid brandId, string brandName, string? oldLogoUrl, string newLogoUrl, Guid? userId = null)
        : base(userId)
    {
        BrandId = brandId;
        BrandName = brandName;
        OldLogoUrl = oldLogoUrl;
        NewLogoUrl = newLogoUrl;
    }
}