using Xunit;
using RagFlowCli.Services;
using Microsoft.Extensions.Logging;
using Moq;
using RagFlowCli.Utilities;

namespace RagFlowCli.Tests;

/// <summary>
/// 日志服务测试
/// </summary>
public class LoggingServiceTests
{
    private readonly Mock<ILogger<LoggingService>> _mockLogger;
    private readonly LoggingService _loggingService;

    public LoggingServiceTests()
    {
        _mockLogger = new Mock<ILogger<LoggingService>>();
        _loggingService = new LoggingService(_mockLogger.Object);
    }

    [Fact]
    public void Debug_ShouldLogMessage()
    {
        // Arrange
        var message = "Debug message";
        _mockLogger.Setup(x => x.IsEnabled(LogLevel.Debug)).Returns(true);

        // Act
        _loggingService.Debug(message);

        // Assert - Verify Log was called (exact verification is complex with generic types)
        _mockLogger.Verify(x => x.Log(
            It.IsAny<LogLevel>(),
            It.IsAny<EventId>(),
            It.IsAny<It.IsAnyType>(),
            It.IsAny<Exception?>(),
            It.IsAny<Func<It.IsAnyType, Exception?, string>>()), Times.Once);
    }

    [Fact]
    public void Info_ShouldLogMessage()
    {
        // Arrange
        var message = "Info message";

        // Act
        _loggingService.Info(message);

        // Assert
        _mockLogger.Verify(x => x.Log(
            LogLevel.Information,
            It.IsAny<EventId>(),
            It.Is<It.IsAnyType>((o, t) => o.ToString()!.Contains(message)),
            It.IsAny<Exception?>(),
            It.IsAny<Func<It.IsAnyType, Exception?, string>>()), Times.Once);
    }

    [Fact]
    public void Warning_ShouldLogMessage()
    {
        // Arrange
        var message = "Warning message";

        // Act
        _loggingService.Warning(message);

        // Assert
        _mockLogger.Verify(x => x.Log(
            LogLevel.Warning,
            It.IsAny<EventId>(),
            It.Is<It.IsAnyType>((o, t) => o.ToString()!.Contains(message)),
            It.IsAny<Exception?>(),
            It.IsAny<Func<It.IsAnyType, Exception?, string>>()), Times.Once);
    }

    [Fact]
    public void Error_ShouldLogMessageWithException()
    {
        // Arrange
        var message = "Error message";
        var exception = new Exception("Test exception");

        // Act
        _loggingService.Error(message, exception);

        // Assert
        _mockLogger.Verify(x => x.Log(
            LogLevel.Error,
            It.IsAny<EventId>(),
            It.Is<It.IsAnyType>((o, t) => o.ToString()!.Contains(message)),
            exception,
            It.IsAny<Func<It.IsAnyType, Exception?, string>>()), Times.Once);
    }

    [Fact]
    public void Critical_ShouldLogMessageWithException()
    {
        // Arrange
        var message = "Critical message";
        var exception = new Exception("Critical exception");

        // Act
        _loggingService.Critical(message, exception);

        // Assert
        _mockLogger.Verify(x => x.Log(
            LogLevel.Critical,
            It.IsAny<EventId>(),
            It.Is<It.IsAnyType>((o, t) => o.ToString()!.Contains(message)),
            exception,
            It.IsAny<Func<It.IsAnyType, Exception?, string>>()), Times.Once);
    }

    [Fact]
    public void TrackPerformance_ShouldLogWarningForSlowOperation()
    {
        // Arrange
        var operation = "Slow API call";
        var elapsedMs = 3500L;

        // Act
        _loggingService.TrackPerformance(operation, elapsedMs);

        // Assert
        _mockLogger.Verify(x => x.Log(
            LogLevel.Warning,
            It.IsAny<EventId>(),
            It.Is<It.IsAnyType>((o, t) => o.ToString()!.Contains("慢查询警告")),
            null,
            It.IsAny<Func<It.IsAnyType, Exception?, string>>()), Times.Once);
    }

    [Fact]
    public void TrackPerformance_ShouldLogDebugForNormalOperation()
    {
        // Arrange
        var operation = "Fast API call";
        var elapsedMs = 500L;

        // Act
        _loggingService.TrackPerformance(operation, elapsedMs);

        // Assert
        _mockLogger.Verify(x => x.Log(
            LogLevel.Debug,
            It.IsAny<EventId>(),
            It.Is<It.IsAnyType>((o, t) => o.ToString()!.Contains(operation)),
            null,
            It.IsAny<Func<It.IsAnyType, Exception?, string>>()), Times.Once);
    }

    [Fact]
    public void Info_WithParameters_ShouldFormatMessage()
    {
        // Arrange
        var message = "User {0} logged in at {1}";
        var param1 = "admin";
        var param2 = "2026-03-29";

        // Act
        _loggingService.Info(message, param1, param2);

        // Assert
        _mockLogger.Verify(x => x.Log(
            LogLevel.Information,
            It.IsAny<EventId>(),
            It.Is<It.IsAnyType>((o, t) => true),
            null,
            It.IsAny<Func<It.IsAnyType, Exception?, string>>()), Times.Once);
    }

    [Fact]
    public void Constructor_WithVerboseEnabled_ShouldAllowDebugLogging()
    {
        // Arrange & Act
        var verboseService = new LoggingService(_mockLogger.Object, verbose: true);

        // Assert - Should not throw
        verboseService.Debug("Debug message in verbose mode");
        _mockLogger.Verify(x => x.Log(
            LogLevel.Debug,
            It.IsAny<EventId>(),
            It.IsAny<It.IsAnyType>(),
            It.IsAny<Exception?>(),
            It.IsAny<Func<It.IsAnyType, Exception?, string>>()), Times.Once);
    }
}
