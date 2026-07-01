namespace Carrixx.Domain.Common.Events;

public sealed class BrandCreatedEvent : DomainEvent
{
    public Guid BrandId { get; }
    public string BrandName { get; }
    public string? CountryOfOrigin { get; }

    public BrandCreatedEvent(Guid brandId, string brandName, string? countryOfOrigin, Guid? userId = null)
        : base(userId)
    {
        BrandId = brandId;
        BrandName = brandName;
        CountryOfOrigin = countryOfOrigin;
    }
}