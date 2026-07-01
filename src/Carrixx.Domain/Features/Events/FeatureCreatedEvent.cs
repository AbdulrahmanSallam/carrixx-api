using Carrixx.Domain.Common;

namespace Carrixx.Domain.Features.Events;

public sealed class FeatureCreatedEvent : DomainEvent
{
    public Guid FeatureId { get; }
    public string FeatureName { get; }
    public string Category { get; }

    public FeatureCreatedEvent(Guid featureId, string featureName, string category, Guid? userId = null)
        : base(userId)
    {
        FeatureId = featureId;
        FeatureName = featureName;
        Category = category;
    }
}
