using Carrixx.Domain.Common;

namespace Carrixx.Domain.Features.Events;

public sealed class FeatureUpdatedEvent : DomainEvent
{
    public Guid FeatureId { get; }
    public string FeatureName { get; }
    public Dictionary<string, object> ChangedProperties { get; }

    public FeatureUpdatedEvent(Guid featureId, string featureName, Dictionary<string, object> changedProperties, Guid? userId = null)
        : base(userId)
    {
        FeatureId = featureId;
        FeatureName = featureName;
        ChangedProperties = changedProperties;
    }
}