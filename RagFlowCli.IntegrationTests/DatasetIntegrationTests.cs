using RagFlowCli.Services;
using RagFlowCli.Models;
using Xunit;

namespace RagFlowCli.IntegrationTests;

[Collection("Integration")]
public class DatasetIntegrationTests
{
    private readonly TestConfiguration _config;
    private readonly RagFlowService _service;
    private readonly string? _testDatasetId;

    public DatasetIntegrationTests(TestConfiguration config)
    {
        _config = config;
        _service = new RagFlowService(_config.BaseUrl, _config.ApiKey ?? "");
        _testDatasetId = _config.DatasetId;
    }

    [Fact]
    public async Task ListDatasets_ShouldReturnDatasetList_WhenConfigured()
    {
        if (!_config.IsConfigured)
        {
            throw new SkipTestException(_config.SkipReason ?? "Not configured");
        }

        var result = await _service.ListDatasetsAsync();

        Assert.NotNull(result);
        Assert.IsType<List<Dataset>>(result);
    }

    [Fact]
    public async Task CreateDataset_ShouldReturnCreatedDataset_WhenValidName()
    {
        if (!_config.IsConfigured)
        {
            throw new SkipTestException(_config.SkipReason ?? "Not configured");
        }

        var testName = $"集成测试数据集_{DateTime.Now:yyyyMMddHHmmss}";
        var testDescription = "自动化集成测试创建的数据集";
        string? createdDatasetId = null;

        try
        {
            var result = await _service.CreateDatasetAsync(testName, testDescription);

            Assert.NotNull(result);
            Assert.Equal(testName, result.Name);
            Assert.False(string.IsNullOrEmpty(result.Id));
            
            createdDatasetId = result.Id;
        }
        finally
        {
            if (!string.IsNullOrEmpty(createdDatasetId))
            {
                try
                {
                    await _service.DeleteDatasetsAsync(new List<string> { createdDatasetId });
                }
                catch (Exception ex)
                {
                    // 记录清理错误但不中断测试
                    Console.WriteLine($"⚠️  测试清理失败：{ex.Message}");
                }
            }
        }
    }

    [Fact(Skip = "需要有效的数据集 ID")]
    public async Task GetKnowledgeGraph_ShouldReturnGraph_WhenDatasetExists()
    {
        if (!_config.IsConfigured || string.IsNullOrEmpty(_config.DatasetId))
        {
            throw new SkipTestException(_config.SkipReason ?? "需要配置 TEST_DATASET_ID");
        }

        var result = await _service.GetKnowledgeGraphAsync(_config.DatasetId);

        Assert.NotNull(result);
    }

    [Fact(Skip = "需要有效的数据集 ID")]
    public async Task UpdateDataset_ShouldReturnUpdatedDataset_WhenDatasetExists()
    {
        if (!_config.IsConfigured || string.IsNullOrEmpty(_config.DatasetId))
        {
            throw new SkipTestException(_config.SkipReason ?? "需要配置 TEST_DATASET_ID");
        }

        var newName = $"更新后的测试数据集_{DateTime.Now:yyyyMMddHHmmss}";

        var success = await _service.UpdateDatasetAsync(_config.DatasetId, name: newName);

        Assert.True(success);
    }
}

public class SkipTestException : Exception
{
    public SkipTestException(string reason) : base(reason) { }
}
