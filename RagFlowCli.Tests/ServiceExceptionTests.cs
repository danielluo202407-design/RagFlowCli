using Xunit;
using RagFlowCli.Services;

namespace RagFlowCli.Tests;

public class RagFlowExceptionTests
{
    [Fact]
    public void Constructor_ShouldSetCodeAndMessage()
    {
        // Arrange & Act
        var exception = new RagFlowException(404, "Not found");
        
        // Assert
        Assert.Equal(404, exception.Code);
        Assert.Equal("Not found", exception.Message);
    }
    
    [Fact]
    public void Constructor_ShouldHandleNegativeCode()
    {
        // Arrange & Act
        var exception = new RagFlowException(-1, "Unknown error");
        
        // Assert
        Assert.Equal(-1, exception.Code);
        Assert.Equal("Unknown error", exception.Message);
    }
    
    [Fact]
    public void Constructor_ShouldHandleEmptyMessage()
    {
        // Arrange & Act
        var exception = new RagFlowException(500, string.Empty);
        
        // Assert
        Assert.Equal(500, exception.Code);
        Assert.Empty(exception.Message);
    }
    
    [Fact]
    public void Constructor_ShouldHandleNullMessage()
    {
        // Arrange & Act
        var exception = new RagFlowException(400, null!);
        
        // Assert
        Assert.Equal(400, exception.Code);
        // Message might not be empty due to base Exception behavior
        Assert.NotNull(exception.Message);
    }
    
    [Fact]
    public void Exception_IsDerivedFromException()
    {
        // Arrange & Act
        var exception = new RagFlowException(500, "Error");
        
        // Assert
        Assert.IsAssignableFrom<Exception>(exception);
    }
}
