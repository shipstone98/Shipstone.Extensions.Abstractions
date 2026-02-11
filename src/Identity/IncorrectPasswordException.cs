using System;

namespace Shipstone.Extensions.Identity;

/// <summary>
/// Represents the exception that is thrown when a provided password is not correct.
/// </summary>
public class IncorrectPasswordException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="IncorrectPasswordException" /> class.
    /// </summary>
    public IncorrectPasswordException() { }

    /// <summary>
    /// Initializes a new instance of the <see cref="IncorrectPasswordException" /> class with a specified error message.
    /// </summary>
    /// <param name="message">The error message that explains the reason for the exception, or <c>null</c>.</param>
    public IncorrectPasswordException(String? message) : base(message) { }

    /// <summary>
    /// Initializes a new instance of the <see cref="IncorrectPasswordException" /> class with a specified error message and a reference to the inner exception that is the cause of this exception.
    /// </summary>
    /// <param name="message">The error message that explains the reason for the exception, or <c>null</c>.</param>
    /// <param name="innerException">The exception that is the cause of the current exception, or <c>null</c>.</param>
    public IncorrectPasswordException(
        String? message,
        Exception? innerException
    )
        : base(message, innerException)
    { }
}
