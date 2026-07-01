using Carrixx.Domain.Inquiries.Events;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Carrixx.Application.Events;

public sealed class InquiryCreatedEventHandler : INotificationHandler<InquiryCreatedEvent>
{
    private readonly ILogger<InquiryCreatedEventHandler> _logger;

    public InquiryCreatedEventHandler(ILogger<InquiryCreatedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(InquiryCreatedEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Inquiry created: {InquiryId} - Customer: {CustomerName} - Email: {CustomerEmail}",
            notification.InquiryId, notification.CustomerName, notification.CustomerEmail);
        return Task.CompletedTask;
    }
}