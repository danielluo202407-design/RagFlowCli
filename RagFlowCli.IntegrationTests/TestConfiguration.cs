using Microsoft.Extensions.Configuration;
using Xunit;

namespace RagFlowCli.IntegrationTests;

/// <summary>
/// 测试配置类
/// 从环境变量读取 RAGFlow API 配置
/// </summary>
public sealed class TestConfiguration : IDisposable
{
    private readonly IConfiguration _configuration;
    private readonly string? _apiKey;
    private readonly string? _baseUrl;
    private readonly string? _datasetId;
    private readonly string? _chatId;
    private readonly string? _agentId;

    public TestConfiguration()
    {
        _configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.test.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        _apiKey = _configuration["RAGFLOW_API_KEY"];
        _baseUrl = _configuration["RAGFLOW_BASE_URL"] ?? "https://ragflow.getac.com";
        _datasetId = _configuration["TEST_DATASET_ID"];
        _chatId = _configuration["TEST_CHAT_ID"];
        _agentId = _configuration["TEST_AGENT_ID"];
    }

    public string? ApiKey => _apiKey;
    public string BaseUrl => _baseUrl;
    public string? DatasetId => _datasetId;
    public string? ChatId => _chatId;
    public string? AgentId => _agentId;

    /// <summary>
    /// 检查是否配置了集成测试所需的环境变量
    /// </summary>
    public bool IsConfigured => !string.IsNullOrEmpty(_apiKey);

    /// <summary>
    /// 获取跳过原因（如果未配置）
    /// </summary>
    public string? SkipReason => IsConfigured ? null : "集成测试需要配置 RAGFLOW_API_KEY 环境变量";

    public void Dispose()
    {
        // 清理资源（如果需要）
    }
}

/// <summary>
/// 集成测试集合
/// 用于将集成测试与单元测试区分开
/// </summary>
[CollectionDefinition("Integration")]
public class IntegrationCollection : ICollectionFixture<TestConfiguration>
{
    // 集合定义
}
