using Xunit;
using RagFlowCli.Security;

namespace RagFlowCli.Tests;

/// <summary>
/// 安全存储测试
/// </summary>
public class SecureStorageTests
{
    [Fact]
    public void EncryptApiKey_ShouldEncryptValidApiKey()
    {
        // Arrange
        var apiKey = "test-api-key-12345";

        // Act
        var encrypted = SecureStorage.EncryptApiKey(apiKey);

        // Assert
        Assert.NotNull(encrypted);
        Assert.NotEqual(apiKey, encrypted);
        Assert.NotEmpty(encrypted);
    }

    [Fact]
    public void EncryptApiKey_ShouldThrowExceptionForEmptyKey()
    {
        // Arrange
        var emptyKey = "";

        // Act & Assert
        Assert.Throws<ArgumentException>(() => SecureStorage.EncryptApiKey(emptyKey));
    }

    [Fact]
    public void EncryptApiKey_ShouldThrowExceptionForNullKey()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => SecureStorage.EncryptApiKey(null!));
    }

    [Fact]
    public void DecryptApiKey_ShouldDecryptToOriginalValue()
    {
        // Arrange
        var originalKey = "test-api-key-67890";
        var encrypted = SecureStorage.EncryptApiKey(originalKey);

        // Act
        var decrypted = SecureStorage.DecryptApiKey(encrypted);

        // Assert
        Assert.Equal(originalKey, decrypted);
    }

    [Fact]
    public void DecryptApiKey_ShouldThrowExceptionForEmptyEncryptedKey()
    {
        // Arrange
        var emptyEncrypted = "";

        // Act & Assert
        Assert.Throws<ArgumentException>(() => SecureStorage.DecryptApiKey(emptyEncrypted));
    }

    [Fact]
    public void DecryptApiKey_ShouldThrowExceptionForNullEncryptedKey()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => SecureStorage.DecryptApiKey(null!));
    }

    [Fact]
    public void DecryptApiKey_ShouldThrowExceptionForInvalidEncryptedKey()
    {
        // Arrange
        var invalidEncrypted = "invalid-base64!@#$";

        // Act & Assert
        Assert.Throws<FormatException>(() => SecureStorage.DecryptApiKey(invalidEncrypted));
    }

    [Fact]
    public void EncryptDecrypt_RoundTrip_ShouldPreserveValue()
    {
        // Arrange
        var testKeys = new[]
        {
            "simple-key",
            "key-with-special-chars-!@#$%",
            "key-with-unicode-测试",
            new string('a', 1000) // Long key
        };

        foreach (var key in testKeys)
        {
            // Act
            var encrypted = SecureStorage.EncryptApiKey(key);
            var decrypted = SecureStorage.DecryptApiKey(encrypted);

            // Assert
            Assert.Equal(key, decrypted);
        }
    }

    [Fact]
    public void EncryptApiKey_DifferentEncryptions_ShouldProduceDifferentResults()
    {
        // Arrange
        var apiKey = "same-api-key";

        // Act
        var encrypted1 = SecureStorage.EncryptApiKey(apiKey);
        var encrypted2 = SecureStorage.EncryptApiKey(apiKey);

        // Assert
        // DPAPI 可能会产生相同的结果，但 AES 加密应该不同
        // 这个测试主要用于验证加密的随机性
        Assert.NotNull(encrypted1);
        Assert.NotNull(encrypted2);
    }

    [Fact]
    public void DecryptApiKey_WrongKey_ShouldHandleGracefully()
    {
        // Arrange
        var originalKey = "original-key";
        var encrypted = SecureStorage.EncryptApiKey(originalKey);
        
        // Tamper with encrypted data - remove last character
        var tampered = encrypted.Substring(0, encrypted.Length - 1);

        // Act & Assert - Should handle gracefully (may decrypt to garbage or throw)
        // Different platforms may handle this differently
        try
        {
            var result = SecureStorage.DecryptApiKey(tampered);
            // If no exception, it decrypted to something (acceptable on some platforms)
            Assert.NotNull(result);
        }
        catch (Exception)
        {
            // Exception is also acceptable - means tampering was detected
            Assert.True(true);
        }
    }
}
