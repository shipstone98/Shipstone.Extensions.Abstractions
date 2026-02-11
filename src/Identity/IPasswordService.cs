using System;

namespace Shipstone.Extensions.Identity;

/// <summary>
/// Defines methods for hashing, validating, and verifying passwords.
/// </summary>
public interface IPasswordService
{
    /// <summary>
    /// Hashes the specified password.
    /// </summary>
    /// <param name="password">The password to hash.</param>
    /// <returns>The hashed representation of <c><paramref name="password" /></c>.</returns>
    /// <exception cref="ArgumentNullException"><c><paramref name="password" /></c> is <c>null</c>.</exception>
    String Hash(String password);

    /// <summary>
    /// Validates the specified password.
    /// </summary>
    /// <param name="password">The password to validate.</param>
    /// <exception cref="ArgumentNullException"><c><paramref name="password" /></c> is <c>null</c>.</exception>
    /// <exception cref="PasswordNotValidException"><c><paramref name="password" /></c> is not a valid password.</exception>
    void Validate(String password);

    /// <summary>
    /// Verifies the specified password against the specified password hash.
    /// </summary>
    /// <param name="passwordHash">The hashed representation of the password to verify against.</param>
    /// <param name="password">The password to verify against <c><paramref name="passwordHash" /></c>.</param>
    /// <returns><c>true</c> if <c><paramref name="passwordHash" /></c> is secure; <c>false</c> if <c><paramref name="passwordHash" /></c> was encoded using a deprecated algorithm and should be rehashed.</returns>
    /// <exception cref="ArgumentNullException"><c><paramref name="passwordHash" /></c> is <c>null</c> -or- <c><paramref name="password" /></c> is <c>null</c>.</exception>
    /// <exception cref="IncorrectPasswordException">The provided password hash does not match the hashed representation of the provided password.</exception>
    bool Verify(String passwordHash, String password);
}
