using System;

namespace Shipstone.Extensions.Notifications;

/// <summary>
/// Represents a consumer of a notification.
/// </summary>
public interface INotificationConsumer
{
    /// <summary>
    /// Gets the token associated with the consumer.
    /// </summary>
    /// <value>The token associated with the consumer.</value>
    String Token { get; }

    /// <summary>
    /// Gets the type of the consumer.
    /// </summary>
    /// <value>The type of the consumer.</value>
    String Type { get; }
}
