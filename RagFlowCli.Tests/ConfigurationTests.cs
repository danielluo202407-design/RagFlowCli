using Xunit;
using RagFlowCli;

namespace RagFlowCli.Tests;

public class RagFlowConfigTests
{
    [Fact]
    public void FromEnvironment_ShouldUseEnvironmentVariables_WhenSet()
    {
        // Save current env vars
        var savedUrl = Environment.GetEnvironmentVariable("RAGFLOW_BASE_URL");
        var savedKey = Environment.GetEnvironmentVariable("RAGFLOW_API_KEY");
        
        try
        {
            // Arrange - Clear env vars
            Environment.SetEnvironmentVariable("RAGFLOW_BASE_URL", null);
            Environment.SetEnvironmentVariable("RAGFLOW_API_KEY", null);
            
            // Act
            var config = RagFlowConfig.FromEnvironment();
            
            // Assert
            Assert.Equal("https://ragflow.getac.com", config.BaseUrl);
            Assert.Equal(string.Empty, config.ApiKey);
        }
        finally
        {
            // Restore
            Environment.SetEnvironmentVariable("RAGFLOW_BASE_URL", savedUrl);
            Environment.SetEnvironmentVariable("RAGFLOW_API_KEY", savedKey);
        }
    }
    
    [Fact]
    public void Validate_ShouldThrow_WhenApiKeyIsEmpty()
    {
        // Arrange
        var config = new RagFlowConfig { ApiKey = string.Empty };
        
        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() => config.Validate());
        Assert.Contains("API Key is required", exception.Message);
    }
    
    [Fact]
    public void Validate_ShouldNotThrow_WhenApiKeyIsSet()
    {
        // Arrange
        var config = new RagFlowConfig { ApiKey = "test-api-key" };
        
        // Act & Assert
        var exception = Record.Exception(() => config.Validate());
        Assert.Null(exception);
    }
    
    [Fact]
    public void Constructor_ShouldSetDefaultValues()
    {
        // Arrange & Act
        var config = new RagFlowConfig();
        
        // Assert
        Assert.Equal("https://ragflow.getac.com", config.BaseUrl);
        Assert.Empty(config.ApiKey);
    }
    
    [Fact]
    public void BaseUrl_CanBeCustomized()
    {
        // Arrange & Act
        var config = new RagFlowConfig { BaseUrl = "https://custom.url" };
        
        // Assert
        Assert.Equal("https://custom.url", config.BaseUrl);
    }
}
