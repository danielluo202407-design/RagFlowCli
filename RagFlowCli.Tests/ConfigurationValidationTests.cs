using Xunit;
using RagFlowCli;

namespace RagFlowCli.Tests;

/// <summary>
/// 配置验证测试
/// </summary>
public class RagFlowConfigValidationTests
{
    [Fact]
    public void Validate_ShouldThrowExceptionForEmptyApiKey()
    {
        // Arrange
        var config = new RagFlowConfig
        {
            ApiKey = "",
            BaseUrl = "https://test.com"
        };

        // Act & Assert
        var ex = Assert.Throws<InvalidOperationException>(() => config.Validate());
        Assert.Contains("API Key", ex.Message);
    }

    [Fact]
    public void Validate_ShouldThrowExceptionForNullApiKey()
    {
        // Arrange
        var config = new RagFlowConfig
        {
            ApiKey = null!,
            BaseUrl = "https://test.com"
        };

        // Act & Assert
        var ex = Assert.Throws<InvalidOperationException>(() => config.Validate());
        Assert.Contains("API Key", ex.Message);
    }

    [Fact]
    public void Validate_ShouldThrowExceptionForEmptyBaseUrl()
    {
        // Arrange
        var config = new RagFlowConfig
        {
            ApiKey = "test-key",
            BaseUrl = ""
        };

        // Act & Assert
        var ex = Assert.Throws<InvalidOperationException>(() => config.Validate());
        Assert.Contains("Base URL", ex.Message);
    }

    [Fact]
    public void Validate_ShouldThrowExceptionForInvalidUrlFormat()
    {
        // Arrange
        var config = new RagFlowConfig
        {
            ApiKey = "test-key",
            BaseUrl = "not-a-valid-url"
        };

        // Act & Assert
        var ex = Assert.Throws<InvalidOperationException>(() => config.Validate());
        Assert.Contains("Invalid Base URL format", ex.Message);
    }

    [Fact]
    public void Validate_ShouldThrowExceptionForUrlWithoutProtocol()
    {
        // Arrange
        var config = new RagFlowConfig
        {
            ApiKey = "test-key",
            BaseUrl = "ragflow.example.com"
        };

        // Act & Assert - Invalid format error is thrown
        var ex = Assert.Throws<InvalidOperationException>(() => config.Validate());
        Assert.Contains("Invalid Base URL format", ex.Message);
    }

    [Theory]
    [InlineData("http://valid.com")]
    [InlineData("https://valid.com")]
    [InlineData("HTTP://VALID.COM")]
    [InlineData("HTTPS://VALID.COM")]
    public void Validate_ShouldAcceptValidUrls(string validUrl)
    {
        // Arrange
        var config = new RagFlowConfig
        {
            ApiKey = "test-key",
            BaseUrl = validUrl
        };

        // Act & Assert - Should not throw
        var ex = Record.Exception(() => config.Validate());
        Assert.Null(ex);
    }

    [Fact]
    public void Validate_ShouldThrowExceptionForEmptyDatasetId()
    {
        // Arrange
        var config = new RagFlowConfig
        {
            ApiKey = "test-key",
            BaseUrl = "https://test.com",
            DefaultDatasetIds = new List<string> { "valid-id", "", "another-id" }
        };

        // Act & Assert
        var ex = Assert.Throws<InvalidOperationException>(() => config.Validate());
        Assert.Contains("cannot be empty strings", ex.Message);
    }

    [Fact]
    public void Validate_ShouldThrowExceptionForWhitespaceDatasetId()
    {
        // Arrange
        var config = new RagFlowConfig
        {
            ApiKey = "test-key",
            BaseUrl = "https://test.com",
            DefaultDatasetIds = new List<string> { "valid-id", "   ", "another-id" }
        };

        // Act & Assert
        var ex = Assert.Throws<InvalidOperationException>(() => config.Validate());
        Assert.Contains("cannot be empty strings", ex.Message);
    }

    [Fact]
    public void Validate_ShouldAcceptValidDatasetIds()
    {
        // Arrange
        var config = new RagFlowConfig
        {
            ApiKey = "test-key",
            BaseUrl = "https://test.com",
            DefaultDatasetIds = new List<string> { "id1", "id2", "id3" }
        };

        // Act & Assert - Should not throw
        var ex = Record.Exception(() => config.Validate());
        Assert.Null(ex);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-100)]
    public void Validate_ShouldThrowExceptionForNonPositiveTopK(int invalidTopK)
    {
        // Arrange
        var config = new RagFlowConfig
        {
            ApiKey = "test-key",
            BaseUrl = "https://test.com",
            DefaultTopK = invalidTopK
        };

        // Act & Assert
        var ex = Assert.Throws<InvalidOperationException>(() => config.Validate());
        Assert.Contains("Top-K must be greater than 0", ex.Message);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(5)]
    [InlineData(100)]
    public void Validate_ShouldAcceptPositiveTopK(int validTopK)
    {
        // Arrange
        var config = new RagFlowConfig
        {
            ApiKey = "test-key",
            BaseUrl = "https://test.com",
            DefaultTopK = validTopK
        };

        // Act & Assert - Should not throw
        var ex = Record.Exception(() => config.Validate());
        Assert.Null(ex);
    }

    [Fact]
    public void Validate_ShouldAcceptNullTopK()
    {
        // Arrange
        var config = new RagFlowConfig
        {
            ApiKey = "test-key",
            BaseUrl = "https://test.com",
            DefaultTopK = null
        };

        // Act & Assert - Should not throw
        var ex = Record.Exception(() => config.Validate());
        Assert.Null(ex);
    }

    [Fact]
    public void Validate_ShouldAcceptEmptyDatasetIdsList()
    {
        // Arrange
        var config = new RagFlowConfig
        {
            ApiKey = "test-key",
            BaseUrl = "https://test.com",
            DefaultDatasetIds = new List<string>()
        };

        // Act & Assert - Should not throw
        var ex = Record.Exception(() => config.Validate());
        Assert.Null(ex);
    }

    [Fact]
    public void Validate_ShouldAcceptNullDatasetIds()
    {
        // Arrange
        var config = new RagFlowConfig
        {
            ApiKey = "test-key",
            BaseUrl = "https://test.com",
            DefaultDatasetIds = null
        };

        // Act & Assert - Should not throw
        var ex = Record.Exception(() => config.Validate());
        Assert.Null(ex);
    }

    [Fact]
    public void Validate_CompleteValidConfig_ShouldNotThrow()
    {
        // Arrange
        var config = new RagFlowConfig
        {
            ApiKey = "test-api-key",
            BaseUrl = "https://ragflow.example.com",
            DefaultDatasetIds = new List<string> { "dataset-1", "dataset-2" },
            DefaultTopK = 10,
            DefaultChatId = "chat-123",
            DefaultAgentId = "agent-456",
            DefaultModel = "qwen-plus"
        };

        // Act & Assert - Should not throw
        var ex = Record.Exception(() => config.Validate());
        Assert.Null(ex);
    }
}
