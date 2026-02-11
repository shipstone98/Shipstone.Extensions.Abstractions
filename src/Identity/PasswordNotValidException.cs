using System;

namespace Shipstone.Extensions.Identity;

/// <summary>
/// Represents the exception that is thrown when a provided password is not valid.
/// </summary>
public class PasswordNotValidException : ArgumentException
{
    private readonly PasswordRequirements _failedRequirements;

    /// <summary>
    /// Gets the requirements that were failed.
    /// </summary>
    /// <value>A bitwise combination of the <see cref="PasswordRequirements" /> values that were failed.</value>
    public PasswordRequirements FailedRequirements => this._failedRequirements;

    /// <inheritdoc />
    public override String Message
    {
        get
        {
            String message = base.Message;

            if (this._failedRequirements == PasswordRequirements.None)
            {
                return message;
            }

            return $"{message}{Environment.NewLine}{this._failedRequirements} are failed requirements.";
        }
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="PasswordNotValidException" /> class.
    /// </summary>
    public PasswordNotValidException() { }

    /// <summary>
    /// Initializes a new instance of the <see cref="PasswordNotValidException" /> class with a specified error message.
    /// </summary>
    /// <param name="message">The error message that explains the reason for the exception, or <c>null</c>.</param>
    public PasswordNotValidException(String? message) : base(message) { }

    /// <summary>
    /// Initializes a new instance of the <see cref="PasswordNotValidException" /> class with a specified error message, the requirements that were failed, and a reference to the inner exception that is the cause of this exception.
    /// </summary>
    /// <param name="message">The error message that explains the reason for the exception, or <c>null</c>.</param>
    /// <param name="failedRequirements">A bitwise combination of the <see cref="PasswordRequirements" /> values that were failed.</param>
    /// <param name="innerException">The exception that is the cause of the current exception, or <c>null</c>.</param>
    public PasswordNotValidException(
        String? message,
        PasswordRequirements failedRequirements,
        Exception? innerException
    )
        : base(message, innerException) =>
            this._failedRequirements = failedRequirements;

    /// <summary>
    /// Initializes a new instance of the <see cref="PasswordNotValidException" /> class with a specified error message and a reference to the inner exception that is the cause of this exception.
    /// </summary>
    /// <param name="message">The error message that explains the reason for the exception, or <c>null</c>.</param>
    /// <param name="innerException">The exception that is the cause of the current exception, or <c>null</c>.</param>
    public PasswordNotValidException(
        String? message,
        Exception? innerException
    )
        : base(message, innerException)
    { }

    /// <summary>
    /// Initializes a new instance of the <see cref="PasswordNotValidException" /> class with the name of the parameter that causes this exception, the requirements that were failed, and a specified error message.
    /// </summary>
    /// <param name="paramName">The name of the parameter that caused the current exception, or <c>null</c>.</param>
    /// <param name="failedRequirements">A bitwise combination of the <see cref="PasswordRequirements" /> values that were failed.</param>
    /// <param name="message">The error message that explains the reason for the exception, or <c>null</c>.</param>
    public PasswordNotValidException(
        String? paramName,
        PasswordRequirements failedRequirements,
        String? message
    )
        : base(message, paramName) =>
            this._failedRequirements = failedRequirements;

    /// <summary>
    /// Initializes a new instance of the <see cref="PasswordNotValidException" /> class with the name of the parameter that causes this exception and a specified error message.
    /// </summary>
    /// <param name="paramName">The name of the parameter that caused the current exception, or <c>null</c>.</param>
    /// <param name="message">The error message that explains the reason for the exception, or <c>null</c>.</param>
    public PasswordNotValidException(String? paramName, String? message)
        : base(message, paramName)
    { }
}
