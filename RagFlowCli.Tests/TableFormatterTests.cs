using Xunit;
using RagFlowCli.Utilities;

namespace RagFlowCli.Tests;

/// <summary>
/// TableFormatter 测试
/// </summary>
public class TableFormatterTests
{
    [Fact]
    public void FormatDateTime_WithNullTimestamp_ShouldReturnNA()
    {
        // Arrange
        long? timestamp = null;

        // Act
        var result = TableFormatter.FormatDateTime(timestamp);

        // Assert
        Assert.Equal("N/A", result);
    }

    [Fact]
    public void FormatDateTime_WithValidTimestamp_ShouldReturnFormattedDate()
    {
        // Arrange - 2026-03-29 12:00:00 UTC
        var timestamp = 1774814400L;

        // Act
        var result = TableFormatter.FormatDateTime(timestamp);

        // Assert
        Assert.Matches(@"\d{4}-\d{2}-\d{2} \d{2}:\d{2}:\d{2}", result);
    }

    [Fact]
    public void FormatDateTime_WithZeroTimestamp_ShouldReturnValidDate()
    {
        // Arrange
        long? timestamp = 0;

        // Act
        var result = TableFormatter.FormatDateTime(timestamp);

        // Assert
        Assert.NotEqual("N/A", result);
    }

    [Fact]
    public void FormatDateTime_WithNegativeTimestamp_ShouldReturnOriginalValue()
    {
        // Arrange
        long? timestamp = -1;

        // Act
        var result = TableFormatter.FormatDateTime(timestamp);

        // Assert - Should not throw, return original value or N/A
        Assert.NotNull(result);
    }

    [Fact]
    public void FormatDateTime_WithVeryLargeTimestamp_ShouldHandleGracefully()
    {
        // Arrange
        long? timestamp = 9999999999;

        // Act
        var result = TableFormatter.FormatDateTime(timestamp);

        // Assert - Should not throw
        Assert.NotNull(result);
    }

    [Fact]
    public void FormatFileSize_WithZero_ShouldReturnZeroBytes()
    {
        // Arrange
        long size = 0;

        // Act
        var result = TableFormatter.FormatFileSize(size);

        // Assert
        Assert.Contains("B", result);
    }

    [Fact]
    public void FormatFileSize_WithBytes_ShouldReturnBytes()
    {
        // Arrange
        long size = 512;

        // Act
        var result = TableFormatter.FormatFileSize(size);

        // Assert
        Assert.Equal("512 B", result);
    }

    [Fact]
    public void FormatFileSize_WithKilobytes_ShouldReturnKB()
    {
        // Arrange
        long size = 2048;

        // Act
        var result = TableFormatter.FormatFileSize(size);

        // Assert
        Assert.Contains("KB", result);
    }

    [Fact]
    public void FormatFileSize_WithMegabytes_ShouldReturnMB()
    {
        // Arrange
        long size = 2097152;

        // Act
        var result = TableFormatter.FormatFileSize(size);

        // Assert
        Assert.Contains("MB", result);
    }

    [Fact]
    public void FormatFileSize_WithGigabytes_ShouldReturnGB()
    {
        // Arrange
        long size = 2147483648;

        // Act
        var result = TableFormatter.FormatFileSize(size);

        // Assert
        Assert.Contains("GB", result);
    }

    [Fact]
    public void FormatFileSize_WithLargeGigabytes_ShouldReturnGB()
    {
        // Arrange
        long size = 5368709120; // 5 GB

        // Act
        var result = TableFormatter.FormatFileSize(size);

        // Assert
        Assert.Contains("5 GB", result);
    }

    [Fact]
    public void Truncate_WithShortString_ShouldReturnOriginal()
    {
        // Arrange
        var text = "Short";
        var maxLength = 10;

        // Act
        var result = TableFormatter.Truncate(text, maxLength);

        // Assert
        Assert.Equal(text, result);
    }

    [Fact]
    public void Truncate_WithLongString_ShouldTruncate()
    {
        // Arrange
        var text = "This is a very long string that should be truncated";
        var maxLength = 10;

        // Act
        var result = TableFormatter.Truncate(text, maxLength);

        // Assert - Truncate adds "..." if longer than maxLength
        Assert.True(result.Length > maxLength); // Includes "..."
        Assert.Contains("...", result);
    }

    [Fact]
    public void Truncate_WithExactLength_ShouldReturnOriginal()
    {
        // Arrange
        var text = "Exact Length";
        var maxLength = 12;

        // Act
        var result = TableFormatter.Truncate(text, maxLength);

        // Assert
        Assert.Equal(text, result);
    }

    [Fact]
    public void Truncate_WithEmptyString_ShouldReturnEmpty()
    {
        // Arrange
        var text = "";

        // Act
        var result = TableFormatter.Truncate(text, 10);

        // Assert - Empty string returns empty (not null)
        Assert.Equal("", result);
    }

    [Fact]
    public void Truncate_WithShortString_ShouldReturnOriginalForEmpty()
    {
        // Arrange - null input
        string? text = null;

        // Act
        var result = TableFormatter.Truncate(text!, 10);

        // Assert - null returns null (preserves input)
        Assert.Null(result);
    }

    [Fact]
    public void Truncate_WithNullString_ShouldReturnNull()
    {
        // Arrange
        string? text = null;

        // Act
        var result = TableFormatter.Truncate(text!, 10);

        // Assert - Truncate returns null for null input
        Assert.Null(result);
    }

    [Fact]
    public void FormatPercentage_WithZero_ShouldReturnZero()
    {
        // Arrange
        double value = 0.0;

        // Act
        var result = TableFormatter.FormatPercentage(value);

        // Assert
        Assert.Contains("0", result);
        Assert.Contains("%", result);
    }

    [Fact]
    public void FormatPercentage_WithHalf_ShouldReturnFiftyPercent()
    {
        // Arrange
        double value = 0.5;

        // Act
        var result = TableFormatter.FormatPercentage(value);

        // Assert
        Assert.Contains("50", result);
        Assert.Contains("%", result);
    }

    [Fact]
    public void FormatPercentage_WithOne_ShouldReturnHundredPercent()
    {
        // Arrange
        double value = 1.0;

        // Act
        var result = TableFormatter.FormatPercentage(value);

        // Assert
        Assert.Contains("100", result);
        Assert.Contains("%", result);
    }

    [Fact]
    public void FormatPercentage_WithDecimal_ShouldFormatCorrectly()
    {
        // Arrange
        double value = 0.8765;

        // Act
        var result = TableFormatter.FormatPercentage(value);

        // Assert
        Assert.Contains("%", result);
        Assert.Matches(@"\d+\.\d+%", result);
    }

    [Fact]
    public void FormatPercentage_WithNegativeValue_ShouldFormatWithMinus()
    {
        // Arrange
        double value = -0.25;

        // Act
        var result = TableFormatter.FormatPercentage(value);

        // Assert
        Assert.Contains("-", result);
        Assert.Contains("%", result);
    }
}
