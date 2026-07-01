using Carrixx.Domain.Users.Events;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Carrixx.Application.Users.Events;

public sealed class UserLoggedInEventHandler : INotificationHandler<UserLoggedInEvent>
{
    private readonly ILogger<UserLoggedInEventHandler> _logger;

    public UserLoggedInEventHandler(ILogger<UserLoggedInEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(UserLoggedInEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation("User logged in: {UserId} - {Email}",
            notification.UserId, notification.Email);
        return Task.CompletedTask;
    }
}