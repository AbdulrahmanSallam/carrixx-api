using Carrixx.Domain.Common;

namespace Carrixx.Domain.Inquiries.Events;

public sealed class InquiryCreatedEvent : DomainEvent
{
    public Guid InquiryId { get; }
    public Guid? VehicleId { get; }
    public string CustomerName { get; }
    public string CustomerEmail { get; }

    public InquiryCreatedEvent(Guid inquiryId, Guid? vehicleId, string customerName, string customerEmail, Guid? userId = null)
        : base(userId)
    {
        InquiryId = inquiryId;
        VehicleId = vehicleId;
        CustomerName = customerName;
        CustomerEmail = customerEmail;
    }
}