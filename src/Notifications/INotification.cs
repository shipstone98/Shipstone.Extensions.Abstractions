using System;

namespace Shipstone.Extensions.Notifications;

/// <summary>
/// Represents a notification.
/// </summary>
public interface INotification
{
    /// <summary>
    /// Gets the body of the notification.
    /// </summary>
    /// <value>The body of the notification.</value>
    String Body { get; }

    /// <summary>
    /// Gets the title of the notification.
    /// </summary>
    /// <value>The title of the notification.</value>
    String Title { get; }
}
