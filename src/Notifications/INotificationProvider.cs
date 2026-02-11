using System;
using System.Threading;
using System.Threading.Tasks;

namespace Shipstone.Extensions.Notifications;

/// <summary>
/// Represents a provider of notifications.
/// </summary>
public interface INotificationProvider
{
    /// <summary>
    /// Gets the type of the provider.
    /// </summary>
    /// <value>The type of the provider.</value>
    String Type { get; }

    /// <summary>
    /// Asynchronously sends the specified notification to the specified consumer.
    /// </summary>
    /// <param name="notification">The notification to send.</param>
    /// <param name="notificationConsumer">The consumer of <c><paramref name="notification" /></c>.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A <see cref="Task" /> that represents the asynchronous send operation.</returns>
    /// <exception cref="ArgumentNullException"><c><paramref name="notification" /></c> is <c>null</c> -or- <c><paramref name="notificationConsumer" /></c> is <c>null</c>.</exception>
    /// <exception cref="OperationCanceledException">The cancellation token was canceled.</exception>
    Task SendAsync(
        INotification notification,
        INotificationConsumer notificationConsumer,
        CancellationToken cancellationToken
    );
}
