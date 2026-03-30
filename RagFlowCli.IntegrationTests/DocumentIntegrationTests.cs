using RagFlowCli.Services;
using RagFlowCli.Models;
using Xunit;

namespace RagFlowCli.IntegrationTests;

[Collection("Integration")]
public class DocumentIntegrationTests
{
    private readonly TestConfiguration _config;
    private readonly RagFlowService _service;

    public DocumentIntegrationTests(TestConfiguration config)
    {
        _config = config;
        _service = new RagFlowService(_config.BaseUrl, _config.ApiKey ?? "");
    }

    [Fact]
    public async Task ListDocuments_ShouldReturnDocumentList_WhenConfigured()
    {
        if (!_config.IsConfigured || string.IsNullOrEmpty(_config.DatasetId))
        {
            throw new SkipTestException(_config.SkipReason ?? "需要配置 RAGFLOW_API_KEY 和 TEST_DATASET_ID");
        }

        var result = await _service.ListDocumentsAsync(_config.DatasetId);

        Assert.NotNull(result);
        Assert.IsType<List<Document>>(result);
    }

    [Fact(Skip = "需要有效的数据集 ID 和测试文件")]
    public async Task UploadDocument_ShouldReturnSuccess_WhenValidFile()
    {
        if (!_config.IsConfigured || string.IsNullOrEmpty(_config.DatasetId))
        {
            throw new SkipTestException(_config.SkipReason ?? "需要配置 RAGFLOW_API_KEY 和 TEST_DATASET_ID");
        }

        var testFile = Path.GetTempFileName() + ".txt";
        await File.WriteAllTextAsync(testFile, "测试文档内容");

        try
        {
            var result = await _service.UploadDocumentsAsync(_config.DatasetId, new List<string> { testFile });

            Assert.NotNull(result);
            Assert.True(result.Count > 0);
        }
        finally
        {
            if (File.Exists(testFile))
            {
                File.Delete(testFile);
            }
        }
    }

    [Fact(Skip = "需要有效的数据集 ID 和文档 ID")]
    public async Task DeleteDocuments_ShouldReturnSuccess_WhenValidIds()
    {
        if (!_config.IsConfigured || string.IsNullOrEmpty(_config.DatasetId))
        {
            throw new SkipTestException(_config.SkipReason ?? "需要配置 RAGFLOW_API_KEY 和 TEST_DATASET_ID");
        }

        var result = await _service.DeleteDocumentsAsync(_config.DatasetId, new List<string> { "test-doc-id" });

        Assert.True(result);
    }
}
