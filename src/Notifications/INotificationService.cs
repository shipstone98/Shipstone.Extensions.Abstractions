using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Shipstone.Extensions.Notifications;

/// <summary>
/// Defines a method to send notifications.
/// </summary>
public interface INotificationService
{
    /// <summary>
    /// Asynchronously sends the specified notification to the specified consumers.
    /// </summary>
    /// <param name="notification">The notification to send.</param>
    /// <param name="notificationConsumers">A collection containing the consumers of <c><paramref name="notification" /></c>.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A <see cref="Task" /> that represents the asynchronous send operation.</returns>
    /// <exception cref="ArgumentException"><c><paramref name="notificationConsumers" /></c> contains one or more elements that are <c>null</c>.</exception>
    /// <exception cref="ArgumentNullException"><c><paramref name="notification" /></c> is <c>null</c> -or- <c><paramref name="notificationConsumers" /></c> is <c>null</c>.</exception>
    /// <exception cref="OperationCanceledException">The cancellation token was canceled.</exception>
    Task SendAsync(
        INotification notification,
        IEnumerable<INotificationConsumer> notificationConsumers,
        CancellationToken cancellationToken
    );
}
