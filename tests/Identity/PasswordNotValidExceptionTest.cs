using System;
using Xunit;

using Shipstone.Extensions.Identity;

namespace Shipstone.ExtensionsTest.Identity;

public sealed class PasswordNotValidExceptionTest
{
    [Fact]
    public void TestMessage_Get_FailedRequirementsNone()
    {
        // Arrange
        PasswordNotValidException ex = new();

        // Act
        String message = ex.Message;

        // Assert
        Exception expectedEx = new ArgumentException();
        Assert.Equal(expectedEx.Message, message);
    }

    [Fact]
    public void TestMessage_Get_FailedRequirementsNotNone()
    {
        // Arrange
        PasswordRequirements failedRequirements =
            PasswordRequirements.RequiredLength
            | PasswordRequirements.RequiredUniqueChars
            | PasswordRequirements.RequireUppercase
            | PasswordRequirements.RequireLowercase
            | PasswordRequirements.RequireDigit
            | PasswordRequirements.RequireNonAlphanumeric;

        PasswordNotValidException ex =
            new(null, failedRequirements, null as String);

        // Act
        String message = ex.Message;

        // Assert
        Exception expectedEx = new ArgumentException();
        Assert.NotEqual(expectedEx.Message, message);
    }

    [Fact]
    public void TestConstructor_String_PasswordRequirements_Exception()
    {
        // Arrange
        PasswordRequirements failedRequirements =
            PasswordRequirements.RequiredLength
            | PasswordRequirements.RequiredUniqueChars
            | PasswordRequirements.RequireUppercase
            | PasswordRequirements.RequireLowercase
            | PasswordRequirements.RequireDigit
            | PasswordRequirements.RequireNonAlphanumeric;

        // Act
        PasswordNotValidException ex =
            new(null, failedRequirements, null as Exception);

        // Assert
        Assert.Equal(failedRequirements, ex.FailedRequirements);
    }

    [Fact]
    public void TestConstructor_String_PasswordRequirements_String()
    {
        // Arrange
        PasswordRequirements failedRequirements =
            PasswordRequirements.RequiredLength
            | PasswordRequirements.RequiredUniqueChars
            | PasswordRequirements.RequireUppercase
            | PasswordRequirements.RequireLowercase
            | PasswordRequirements.RequireDigit
            | PasswordRequirements.RequireNonAlphanumeric;

        // Act
        PasswordNotValidException ex =
            new(null, failedRequirements, null as String);

        // Assert
        Assert.Equal(failedRequirements, ex.FailedRequirements);
    }
}
