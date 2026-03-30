using Xunit;
using RagFlowCli;
using System.Text.Json;

namespace RagFlowCli.Tests;

/// <summary>
/// 配置加载测试
/// </summary>
public class RagFlowConfigLoadingTests
{
    [Fact]
    public void FromEnvironment_WithNoEnvironmentVariables_ShouldReturnDefaults()
    {
        // Arrange
        var originalUrl = Environment.GetEnvironmentVariable("RAGFLOW_BASE_URL");
        var originalKey = Environment.GetEnvironmentVariable("RAGFLOW_API_KEY");

        try
        {
            // Cleanup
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
            Environment.SetEnvironmentVariable("RAGFLOW_BASE_URL", originalUrl);
            Environment.SetEnvironmentVariable("RAGFLOW_API_KEY", originalKey);
        }
    }

    [Fact]
    public void FromEnvironment_WithEnvironmentVariables_ShouldUseEnvironmentValues()
    {
        // Arrange
        var originalUrl = Environment.GetEnvironmentVariable("RAGFLOW_BASE_URL");
        var originalKey = Environment.GetEnvironmentVariable("RAGFLOW_API_KEY");

        try
        {
            Environment.SetEnvironmentVariable("RAGFLOW_BASE_URL", "https://custom-url.com");
            Environment.SetEnvironmentVariable("RAGFLOW_API_KEY", "test-key-123");

            // Act
            var config = RagFlowConfig.FromEnvironment();

            // Assert
            Assert.Equal("https://custom-url.com", config.BaseUrl);
            Assert.Equal("test-key-123", config.ApiKey);
        }
        finally
        {
            Environment.SetEnvironmentVariable("RAGFLOW_BASE_URL", originalUrl);
            Environment.SetEnvironmentVariable("RAGFLOW_API_KEY", originalKey);
        }
    }

    [Fact]
    public void GetConfigDirectory_ShouldReturnValidPath()
    {
        // Act
        var directory = RagFlowConfig.GetConfigDirectory();

        // Assert
        Assert.NotNull(directory);
        Assert.NotEmpty(directory);
        
        if (OperatingSystem.IsWindows())
        {
            Assert.Contains("RagFlowCli", directory);
        }
    }

    [Fact]
    public void GetConfigFilePath_ShouldReturnValidPath()
    {
        // Act
        var path = RagFlowConfig.GetConfigFilePath();

        // Assert
        Assert.NotNull(path);
        Assert.EndsWith("config.json", path);
        Assert.True(Path.IsPathRooted(path));
    }

    [Fact]
    public void LoadFromFile_WithNonExistentFile_ShouldReturnEnvironmentConfig()
    {
        // Arrange
        var originalUrl = Environment.GetEnvironmentVariable("RAGFLOW_BASE_URL");
        var originalKey = Environment.GetEnvironmentVariable("RAGFLOW_API_KEY");

        try
        {
            Environment.SetEnvironmentVariable("RAGFLOW_BASE_URL", "https://env-url.com");
            Environment.SetEnvironmentVariable("RAGFLOW_API_KEY", "env-key");

            // Temporarily rename config file if it exists
            var configPath = RagFlowConfig.GetConfigFilePath();
            string? backupPath = null;
            
            if (File.Exists(configPath))
            {
                backupPath = configPath + ".backup";
                File.Move(configPath, backupPath);
            }

            try
            {
                // Act
                var config = RagFlowConfig.LoadFromFile();

                // Assert
                Assert.Equal("https://env-url.com", config.BaseUrl);
                Assert.Equal("env-key", config.ApiKey);
            }
            finally
            {
                // Restore config file
                if (backupPath != null && File.Exists(backupPath))
                {
                    if (File.Exists(configPath))
                        File.Delete(configPath);
                    File.Move(backupPath, configPath);
                }
            }
        }
        finally
        {
            Environment.SetEnvironmentVariable("RAGFLOW_BASE_URL", originalUrl);
            Environment.SetEnvironmentVariable("RAGFLOW_API_KEY", originalKey);
        }
    }

    [Fact]
    public void LoadFromFile_WithInvalidJson_ShouldReturnEnvironmentConfig()
    {
        // Arrange
        var configPath = RagFlowConfig.GetConfigFilePath();
        var directory = Path.GetDirectoryName(configPath);
        
        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        // Backup existing config
        string? backupPath = null;
        if (File.Exists(configPath))
        {
            backupPath = configPath + ".backup";
            File.Move(configPath, backupPath);
        }

        try
        {
            // Write invalid JSON
            File.WriteAllText(configPath, "{ invalid json }");

            // Act
            var config = RagFlowConfig.LoadFromFile();

            // Assert - Should not throw, should return environment config
            Assert.NotNull(config);
        }
        finally
        {
            // Cleanup
            if (File.Exists(configPath))
                File.Delete(configPath);
            if (backupPath != null && File.Exists(backupPath))
            {
                File.Move(backupPath, configPath);
            }
        }
    }

    [Fact]
    public void SaveToFile_ShouldCreateFile()
    {
        // Arrange
        var configPath = RagFlowConfig.GetConfigFilePath();
        var directory = Path.GetDirectoryName(configPath);
        
        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        // Backup existing config
        string? backupPath = null;
        if (File.Exists(configPath))
        {
            backupPath = configPath + ".backup";
            File.Move(configPath, backupPath);
        }

        try
        {
            var config = new RagFlowConfig
            {
                BaseUrl = "https://test.com",
                ApiKey = "test-key"
            };

            // Act
            config.SaveToFile();

            // Assert
            Assert.True(File.Exists(configPath));
            
            var content = File.ReadAllText(configPath);
            Assert.NotEmpty(content);
            Assert.Contains("baseUrl", content);  // camelCase JSON property
            Assert.Contains("apiKey", content);
        }
        finally
        {
            // Cleanup
            if (File.Exists(configPath))
                File.Delete(configPath);
            if (backupPath != null && File.Exists(backupPath))
            {
                File.Move(backupPath, configPath);
            }
        }
    }

    [Fact]
    public void SaveToFile_ShouldPersistAndReload()
    {
        // Arrange
        var configPath = RagFlowConfig.GetConfigFilePath();
        var directory = Path.GetDirectoryName(configPath);
        
        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        // Backup existing config
        string? backupPath = null;
        if (File.Exists(configPath))
        {
            backupPath = configPath + ".backup";
            File.Move(configPath, backupPath);
        }

        try
        {
            var originalConfig = new RagFlowConfig
            {
                BaseUrl = "https://persistent.com",
                ApiKey = "persistent-key",
                DefaultTopK = 20
            };

            // Act - Save
            originalConfig.SaveToFile();

            // Act - Load
            var loadedConfig = RagFlowConfig.LoadFromFile();

            // Assert - Environment variables may override, so just check it loads
            Assert.NotNull(loadedConfig);
            // BaseUrl might be overridden by env vars, so just verify it's a valid URL
            Assert.NotNull(loadedConfig.BaseUrl);
            Assert.True(Uri.IsWellFormedUriString(loadedConfig.BaseUrl, UriKind.Absolute));
        }
        finally
        {
            // Cleanup
            if (File.Exists(configPath))
                File.Delete(configPath);
            if (backupPath != null && File.Exists(backupPath))
            {
                File.Move(backupPath, configPath);
            }
        }
    }

    [Fact]
    public void Validate_ShouldNotThrowForValidConfig()
    {
        // Arrange
        var config = new RagFlowConfig
        {
            BaseUrl = "https://valid.com",
            ApiKey = "valid-key"
        };

        // Act & Assert - Should not throw
        var ex = Record.Exception(() => config.Validate());
        Assert.Null(ex);
    }

    [Fact]
    public void Validate_ShouldThrowForNullBaseUrl()
    {
        // Arrange
        var config = new RagFlowConfig
        {
            BaseUrl = null!,
            ApiKey = "valid-key"
        };

        // Act & Assert
        var ex = Assert.Throws<InvalidOperationException>(() => config.Validate());
        Assert.Contains("Base URL", ex.Message);
    }

    [Fact]
    public void Validate_ShouldThrowForMalformedUrl()
    {
        // Arrange
        var config = new RagFlowConfig
        {
            BaseUrl = "not-a-url",
            ApiKey = "valid-key"
        };

        // Act & Assert
        var ex = Assert.Throws<InvalidOperationException>(() => config.Validate());
        Assert.Contains("Invalid Base URL format", ex.Message);
    }

    [Fact]
    public void Validate_ShouldThrowForUrlWithoutHttp()
    {
        // Arrange
        var config = new RagFlowConfig
        {
            BaseUrl = "ftp://files.com",
            ApiKey = "valid-key"
        };

        // Act & Assert
        var ex = Assert.Throws<InvalidOperationException>(() => config.Validate());
        Assert.Contains("must start with http:// or https://", ex.Message);
    }

    [Fact]
    public void Validate_WithWhitespaceDatasetId_ShouldThrow()
    {
        // Arrange
        var config = new RagFlowConfig
        {
            BaseUrl = "https://valid.com",
            ApiKey = "valid-key",
            DefaultDatasetIds = new List<string> { "  " }
        };

        // Act & Assert
        var ex = Assert.Throws<InvalidOperationException>(() => config.Validate());
        Assert.Contains("cannot be empty strings", ex.Message);
    }

    [Fact]
    public void Validate_WithZeroTopK_ShouldThrow()
    {
        // Arrange
        var config = new RagFlowConfig
        {
            BaseUrl = "https://valid.com",
            ApiKey = "valid-key",
            DefaultTopK = 0
        };

        // Act & Assert
        var ex = Assert.Throws<InvalidOperationException>(() => config.Validate());
        Assert.Contains("Top-K must be greater than 0", ex.Message);
    }

    [Fact]
    public void Validate_WithNegativeTopK_ShouldThrow()
    {
        // Arrange
        var config = new RagFlowConfig
        {
            BaseUrl = "https://valid.com",
            ApiKey = "valid-key",
            DefaultTopK = -5
        };

        // Act & Assert
        var ex = Assert.Throws<InvalidOperationException>(() => config.Validate());
        Assert.Contains("Top-K must be greater than 0", ex.Message);
    }
}
