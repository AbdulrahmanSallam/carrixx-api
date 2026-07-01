using Carrixx.Domain.Users.Events;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Carrixx.Application.Users.Events;

public sealed class UserCreatedEventHandler : INotificationHandler<UserCreatedEvent>
{
    private readonly ILogger<UserCreatedEventHandler> _logger;

    public UserCreatedEventHandler(ILogger<UserCreatedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(UserCreatedEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation("User created: {UserId} - {Email} - {FullName} - Role: {Role}",
            notification.UserId, notification.Email, notification.FullName, notification.Role);
        return Task.CompletedTask;
    }
}
