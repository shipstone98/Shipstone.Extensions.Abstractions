using System;

namespace Shipstone.Extensions.Security;

/// <summary>
/// Defines methods to encrypt and decrypt data.
/// </summary>
public interface IEncryptionService
{
    /// <summary>
    /// Decrypts the specified encrypted data.
    /// </summary>
    /// <param name="encryptedData">The encrypted data to decrypt.</param>
    /// <returns>The decrypted representation of <c><paramref name="encryptedData" /></c>.</returns>
    /// <exception cref="ArgumentNullException"><c><paramref name="encryptedData" /></c> is <c>null</c>.</exception>
    String Decrypt(String encryptedData);

    /// <summary>
    /// Encrypts the specified data.
    /// </summary>
    /// <param name="data">The data to encrypt.</param>
    /// <returns>The encrypted representation of <c><paramref name="data" /></c>.</returns>
    /// <exception cref="ArgumentNullException"><c><paramref name="data" /></c> is <c>null</c>.</exception>
    String Encrypt(String data);
}
