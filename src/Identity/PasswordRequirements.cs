using System;

namespace Shipstone.Extensions.Identity;

/// <summary>
/// Defines constants for password requirements. This enumeration supports a bitwise combination of its member values.
/// </summary>
[Flags]
public enum PasswordRequirements
{
    /// <summary>
    /// Represents no requirements.
    /// </summary>
    None = 0,

    /// <summary>
    /// Represents a requirement for the minimum length.
    /// </summary>
    RequiredLength = 1,

    /// <summary>
    /// Represents a requirement for the minimum unique character count.
    /// </summary>
    RequiredUniqueChars = 2,

    /// <summary>
    /// Represents a requirement for a minimum of one uppercase letter characters.
    /// </summary>
    RequireUppercase = 4,

    /// <summary>
    /// Represents a requirement for a minimum of one lowercase letter characters.
    /// </summary>
    RequireLowercase = 8,

    /// <summary>
    /// Represents a requirement for a minimum of one digit characters.
    /// </summary>
    RequireDigit = 16,

    /// <summary>
    /// Represents a requirement for a minimum of one non-alphanumeric characters.
    /// </summary>
    RequireNonAlphanumeric = 32
}
